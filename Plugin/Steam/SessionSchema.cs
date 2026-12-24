using System.Globalization;
using SteamKit2;
using SteamKit2.Internal;

namespace EXAAchievementManager;

// Normal writes require a current raw value. FirstUnlock is restricted to Portal 2.
internal sealed partial class SessionSchema(uint app, uint crc) {
    private sealed record Field(uint Id, uint Original, uint Mask, string Type, KeyValue Definition);
    private readonly Dictionary<string,Field> fields = new(StringComparer.Ordinal);
    internal uint Crc => crc;
    internal Achievement[]? InitialRows { get; private set; }
    internal string? InitialProof { get; private set; }
    private string? firstStatus;
    internal static SessionSchema FirstUnlock(CPlayer_GetUserStats_Response data, uint app, StatTrace trace,
        Achievement[] rows, CPlayer_GetAchievementsProgress_Response progress, bool assumeZero = false) {
        var schema = Parse(data,app);
        schema.firstStatus = "Weckruf gesperrt · Erforderlich sind zwei leere Antworten und 0 von 51 ohne Widersprüche.";
        if (app != 620 || rows.Length != 51 || !trace.EmptyPair || data.stats.Count != 0 || data.crc_stats != 0)
            return schema;
        var resolved = AchievementStates.FromProgress(rows,progress,app);
        var checkedRows = BitPreview.Attach(resolved,app,data,trace,progress);
        if (!checkedRows.Any(x => x.Preview != null)) return schema;
        var block = BitPreview.Map(data,app,rows.Select(x => x.Api).ToHashSet(StringComparer.Ordinal));
        bool assumed = assumeZero && trace.AllEmpty && block is { Id: 0, Index: 1, Known: 0xFFFFFFFEu };
        if (block == null || (block.Known != uint.MaxValue && !assumed)) {
            schema.firstStatus = block is { Id: 0, Index: 1, Known: 0xFFFFFFFEu }
                ? (assumeZero ? "Weckruf gesperrt · Minimalabfrage und CRC-Gegenprobe bestätigen keinen leeren Datensatz." :
                    "Weckruf gesperrt · Bit 0 unbekannt. AssumeZeroForPortalWake ist deaktiviert.")
                : block == null ? "Weckruf gesperrt · Bitzuordnung unvollständig oder mehrdeutig." :
                $"Weckruf gesperrt · Feld #{block.Id} enthält nicht zugeordnete Bits (0x{~block.Known:X8}).";
            return schema;
        }
        schema.firstStatus = "Weckruf gesperrt · Schutz, Fortschrittsregel oder Startwert im Zielfeld.";
        var def = StatDecoder.Fields(data,app)[block.Id];
        if (!ClientField(def) || def["default"].Value is not (null or "0") ||
            def["bits"].Children.Any(bit => !ClientField(bit) || bit["progress"].Children.Count != 0 ||
                bit["default"].Value is not (null or "0"))) return schema;
        schema.fields.Add(BitPreview.Wake,new(block.Id,0,1u << block.Index,"Achievement",def));
        schema.InitialRows = resolved;
        schema.firstStatus = $"Weckruf · Feld #{block.Id}, Bit {block.Index}. Alle 32 Bits aus 0/51 abgeleitet. Nur Erstfreischaltung, Steam-Bestätigung offen.";
        if (assumed) schema.firstStatus = "Experimentelle Nullinitialisierung · Bit 0 wird als 0 angenommen und könnte überschrieben werden. Feld #0 → 0x00000002.";
        schema.InitialProof = (assumed ? "assumed:" : "mapped:") + Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data.schema));
        schema.InitialNotice = schema.firstStatus;
        return schema;
    }
    internal Statistic[] Statistics { get; private set; } = [];
    internal string? InitialNotice { get; private set; }

    internal Grant Permissions(Owner owner) => new(app, owner.Bot, owner.SteamId.ToString(),
        fields.Where(p => p.Value.Mask != 0).Select(p => p.Key).ToArray(),
        fields.Where(p => p.Value.Mask == 0).Select(p => p.Key).ToArray(), 1, 0) {
            FirstUnlockStatus = firstStatus, FirstUnlockOnly = InitialProof != null
        };

    private static bool ClientField(KeyValue field) {
        foreach (var key in new[] { "permission", "bSetByTrustedGS", "bSetByGS", "setby", "protected" }) {
            var value = field[key].Value;
            if (value != null && value != "0" && !value.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
        }
        return true;
    }

    internal static SessionSchema Parse(CPlayer_GetUserStats_Response data, uint app) {
        if (app == 0 || !data.ShouldSerializecrc_stats() || data.schema is not { Length: > 0 })
            throw new ReadError("Steam liefert kein vollständiges Schema mit Versionswert.");
        var schema = new SessionSchema(app, data.crc_stats) { Statistics = StatDecoder.Decode(data, app) };
        var definitions = StatDecoder.Fields(data, app);
        // An omitted protobuf stat_id also reads as zero. Never use it as evidence for field #0.
        if (data.stats.Any(x => !x.ShouldSerializestat_id()) || data.stats.DistinctBy(x => x.stat_id).Count() != data.stats.Count)
            throw new ReadError("Statistik-ID fehlt oder ist mehrdeutig. Keine Schreibfreigabe.");
        var raw = data.stats.ToDictionary(x => x.stat_id);
        void Add(string? name, Field field) {
            if (LocalData.ValidId(name) && !schema.fields.TryAdd(name!, field))
                throw new ReadError("Mehrdeutige Feldnamen im Steam-Schema.");
        }
        foreach (var (id, def) in definitions) {
            if (!raw.TryGetValue(id, out var item) || !item.ShouldSerializestat_value() || !ClientField(def)) continue;
            var type = def["type"].Value?.ToUpperInvariant();
            if (type is "4" or "ACHIEVEMENTS" or "ACHIEVEMENT") {
                HashSet<uint> used = [];
                foreach (var bits in def.Children.Where(x => string.Equals(x.Name,"bits",StringComparison.OrdinalIgnoreCase))) {
                    foreach (var bit in bits.Children) {
                        if (!uint.TryParse(bit.Name, NumberStyles.None, CultureInfo.InvariantCulture, out var index)
                            || index >= 32 || !used.Add(index)) throw new ReadError("Ungültige Bitzuordnung für Achievements.");
                        if (ClientField(bit) && bit["progress"].Children.Count == 0)
                            Add(bit["name"].Value, new(id,item.stat_value,1u << (int)index,"Achievement",def));
                    }
                }
            } else if (def["bits"].Children.Count == 0) {
                if (type is "1" or "INT" or "INTEGER") Add(def["name"].Value, new(id,item.stat_value,0,"Int32",def));
                if (type is "2" or "FLOAT" && float.IsFinite(BitConverter.UInt32BitsToSingle(item.stat_value)))
                    Add(def["name"].Value, new(id,item.stat_value,0,"Float",def));
            }
        }
        return schema;
    }

    internal Change StatChange(StatValue stat, string text) {
        if (!fields.TryGetValue(stat.Name, out var field) || field.Mask != 0 || field.Id != stat.Id ||
            field.Original != stat.Raw || field.Type != stat.Type) throw new ReadError("Statistik nicht freigegeben oder veraltet.");
        double old, next;
        uint bits;
        if (field.Type == "Int32" && int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var i)) {
            old = unchecked((int)stat.Raw);
            next = i;
            bits = unchecked((uint)i);
        } else if (field.Type == "Float" && float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var f)
            && float.IsFinite(f)) {
            old = BitConverter.UInt32BitsToSingle(stat.Raw);
            next = f;
            bits = BitConverter.SingleToUInt32Bits(f);
        } else throw new ReadError("Ungültiger Zahlenwert. Dezimalpunkt verwenden.");
        var def = field.Definition;
        double? Limit(string key) {
            if (def[key].Value is not string value) return null;
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var n) && double.IsFinite(n)
                ? n : throw new ReadError("Unbekannte Statistikgrenze.");
        }
        if (old == next || next < Limit("min") || next > Limit("max") ||
            (Limit("maxchange") is double max && max > 0 && Math.Abs(next-old) > max) ||
            (next < old && def["incrementonly"].Value is not (null or "0" or "false")))
            throw new ReadError("Zielwert unverändert oder außerhalb der Spielregeln.");
        string Format(double value) => field.Type == "Float" ? ((float)value).ToString("R",CultureInfo.InvariantCulture)
            : ((int)value).ToString(CultureInfo.InvariantCulture);
        return new(stat.Name, bits, Format(old), Format(next));
    }

    internal CMsgClientStoreUserStats2 Build(ulong account, uint game, Change[] changes) {
        if (app != game || account == 0 || changes.Length == 0 || changes.DistinctBy(c => c.Name).Count() != changes.Length)
            throw new ReadError("Ungültiger Auftrag für SteamKit.");
        Dictionary<uint,uint> updates = [];
        foreach (var change in changes) {
            if (!fields.TryGetValue(change.Name, out var field)) throw new ReadError("Nicht freigegebenes Feld.");
            uint value = updates.GetValueOrDefault(field.Id,field.Original);
            if (field.Mask == 0) {
                var verified = StatChange(new(field.Id,change.Name,field.Type,field.Original), change.Target);
                if (verified.Value != change.Value) throw new ReadError("Abweichender Statistikwert.");
                value = verified.Value;
            } else {
                if (change.Value > 1 || ((field.Original & field.Mask) != 0) == (change.Value == 1))
                    throw new ReadError("Achievement-Zustand widerspricht dem Steam-Schema.");
                value = change.Value == 1 ? value | field.Mask : value & ~field.Mask;
            }
            updates[field.Id] = value;
        }
        var body = new CMsgClientStoreUserStats2 { game_id = app, settor_steam_id = account,
            settee_steam_id = account, crc_stats = crc };
        foreach (var (id,value) in updates) body.stats.Add(new() { stat_id = id, stat_value = value });
        return body;
    }
}
