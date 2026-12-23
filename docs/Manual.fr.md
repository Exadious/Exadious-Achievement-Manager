# Exadious Achievement Manager · Guide

[English](Manual.md) · [Deutsch](Handbuch.md) · [Русский](Manual.ru.md) · **Français**

[README](../README.fr.md) · [Historique des versions](../CHANGELOG.fr.md) · [ZIP 1.0.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.0.0/Exadious-Achievement-Manager-1.0.0.zip)

## Démarrage rapide

1. Téléchargez le ZIP du plugin pour ASF 7.0.0.12 (.NET 11). Les archives du code source ne contiennent pas la DLL compilée.

2. Arrêtez ASF. Sauvegardez le plugin et ses données hors du répertoire des plugins. Extrayez le ZIP avec la DLL et le dossier web côte à côte. Conservez une seule version.

```text
plugins/ASFAchievementManager/ASFAchievementManager.dll
plugins/ASFAchievementManager/www/
config/ASFAchievementManager/
```

3. Activez IPC, définissez un mot de passe et démarrez ASF. Vérifiez le journal ou utilisez `!ach version`. Ouvrez le tableau de bord avec l’adresse et le port publiés d’ASF. Sélectionnez un bot connecté et recherchez un titre ou un App ID.

[ASF IPC](http://localhost:1242/ASFAchievementManager/) · `!ach version` · `Exadious Achievement Manager 1.0.0.0 loaded`

Depuis la version 0.32.0, aucune migration de données n’est nécessaire. Le nom affiché dans `Settings.Name` devient **Exadious Achievement Manager**. Pour revenir en arrière, arrêtez ASF et restaurez les anciens fichiers du programme. Vérifiez la progression Steam avant de restaurer un ancien plan. Les tâches confirmées peuvent reprendre à la connexion du bot.

## Configuration

Intégrez cette section à la configuration globale existante. Pour consulter Steam en lecture seule, laissez la liste vide et ne définissez aucune politique éditeur. Une propriété inconnue, un type incorrect, un identifiant nul ou un doublon désactive le plugin.

`config/ASF.json`

```json
{
  "ASFAchievementManager": {
    "Enabled": true,
    "LogBotEvents": false,
    "SteamKitApps": [],
    "AssumeZeroForPortalWake": false,
    "AssumeZeroForPortalMissingBlocks": false
  }
}
```

Le paramètre `Enabled` active le plugin, `LogBotEvents` journalise les inscriptions des bots et `SteamKitApps` liste les App ID positifs autorisés. Les deux exceptions Portal 2 sont désactivées par défaut. Redémarrez ASF après modification.

## Tableau de bord et bibliothèque

**Bots** — Vérifiez le compte avant toute action. Sans jeu sélectionné, l’anneau distingue les jeux lancés, jamais lancés et inconnus. Le graphique compte les événements locaux, erreurs comprises. Sélectionnez un jeu pour voir les succès débloqués, verrouillés et inconnus. Les barres comptent les succès encore débloqués selon leur date Steam sur 7 ou 30 jours UTC. Les entrées sans date sont séparées.

**Jeux** — La recherche se met à jour après 180 ms. Passer de la liste aux vignettes conserve la recherche, le tri et la page. Steam fournit les images. Une mention DLC ne prouve pas sa possession.

**Succès** — Recherchez dans les noms et descriptions. Les détails indiquent l’ID API, la visibilité, le DLC, la source, la date et le taux mondial. Les seuils de 1 %, 10 % et 50 % servent uniquement au filtrage. Les taux inconnus apparaissent en dernier. L’API publique de Steam reçoit l’App ID. Le cache dure une heure ou une minute en cas d’échec. Sélectionnez tous les résultats filtrés ou enregistrez des ID dans un profil.

**Statistiques et temps** — Consultez les types et valeurs brutes. Le suivi et les notes horaires restent locaux. Il est impossible d’antidater un succès Steam. Les profils mémorisent un filtre et une sélection sans exécuter d’action.

**Paramètres** — Choisissez la langue, l’un des 14 thèmes, l’espacement, les animations, le paysage, la page d’accueil, la vue, la période, la pagination, la date, l’heure locale ou UTC et le format horaire. Les liens directs sont prioritaires. La réinitialisation ne concerne que ce navigateur et conserve les plans et le statut de lecture. Si le stockage est bloqué, les préférences restent limitées à l’onglet.

**Notifications** — La cloche conserve 50 événements par bot et compte, même lorsque le tableau de bord est fermé. Le filtre important affiche erreurs, interruptions et fins de jeu. Tout marquer comme lu inclut les éléments filtrés. Les alertes temporaires nécessitent un tableau de bord ouvert. Les données Steam et les diagnostics peuvent rester dans leur langue d’origine.

## Automatisation

1. Ouvrez **Automatisation → Ajouter un jeu**, puis un jeu autorisé pour SteamKit et **Succès → Legit Game Unlock**. Le plan couvre tous les succès verrouillés, indépendamment de la sélection manuelle. Les états, les champs de bits enregistrés et les droits d’écriture doivent être disponibles.

2. Laissez le champ vide pour les données intégrées de Portal 2 ou indiquez 2 à 5 SteamID64 d’autres profils publics ayant terminé le jeu à 100 %. Des dates manquantes ou toutes identiques, des données privées ou des ID incompatibles empêchent la recommandation.

3. Vérifiez l’ordre et les premières heures possibles. L’aperçu expire après cinq minutes. La confirmation autorise le plan entier. Si un plan existe, le jeu rejoint sa file. Fermer le navigateur ne suspend pas le traitement.

Les dates identiques partagent un rang. Le tri utilise le rang moyen, puis le rang maximal et l’ID API. Les prérequis narratifs ou coopératifs ne sont pas garantis. Le premier rang reçoit deux minutes. Les autres délais utilisent la médiane des intervalles limités à 2–45 minutes. Une heure supplémentaire est prévue avant de dépasser deux heures cumulées. Ces durées sont estimées. Le plugin ne lance aucun jeu.

**Pause et reprise.** Un seul plan est actif par bot. Le temps restant est enregistré toutes les 30 secondes. Le temps hors ligne ne compte pas. Après une déconnexion, un arrêt planifié ou un redémarrage d’ASF, reconnectez le même bot. Vérifiez la cloche, le prochain ID et le compte à rebours. Une pause manuelle persiste et exige une reprise confirmée. Steam est vérifié avant la reprise et les succès déjà obtenus sont ignorés.

Déplacez ou retirez les jeux en attente sans modifier le délai en cours. Le jeu suivant est enregistré et vérifié avant son propre décompte. Arrêter toute la file annule définitivement les jeux en attente. Une opération déjà envoyée peut aboutir. En cas d’erreur bloquante, vérifiez Steam et l’historique avant de vider la file et de replanifier.

## Commandes et gestion locale

Utilisez les droits Master ou Owner et un bot connecté pour les opérations liées au compte. Pour un autre bot, utilisez `!ach bot Demo games` avec les droits nécessaires sur la cible. Les écritures Steam par chat nécessitent Owner. Remplacez les ID, noms et codes fictifs. Dans la console ASF, omettez le point d’exclamation initial.

Utilisez le nom exact du bot. Le choix vaut pour une commande. Un Master doit disposer de droits sur le bot cible et Owner dispose d’un accès global. SteamKit2 lit les données via la session du bot. Le cache en mémoire conserve la bibliothèque cinq minutes et les détails une minute par bot et compte. Une seule requête par bot et quatre au total sont possibles en parallèle. Après 45 secondes, une commande cesse d’attendre mais une requête envoyée peut encore aboutir.

```text
!ach help
!ach games 2
!ach games time
!ach search Portal 2
!ach search Portal --page 2
!ach search 620
!ach game 620
!ach list 620
!ach stats 620
```

```text
!ach bots
!ach info 620 WIN
!ach help games
!ach help local
!ach help backup
!ach help steam
```

Ajoutez un numéro de page à partir de 1 aux listes de jeux, succès ou statistiques, avec huit entrées par page. La recherche ignore la casse. Utilisez l’ID API pour les modifications. Les noms de profil acceptent 1 à 48 lettres ASCII, chiffres, tirets ou traits de soulignement. Utilisez `off` pour supprimer un favori, un suivi ou une note horaire.

```text
!ach favorite 620 on
!ach favorite 620 WIN on
!ach watch 620 1 on
!ach time 620 WIN 2020-01-02T03:04:05Z
!ach local 620
!ach favorites
!ach recent
!ach profile 620 save Plan hidden WIN
!ach profiles 620
!ach profile 620 rename Plan Ziele
!ach profile 620 delete Ziele confirm
```

## Sauvegardes et récupération

```text
!ach backup 620
!ach backup
!ach backups
!ach backup-delete ID confirm
!ach compare ID1 ID2
!ach export ID
!ach import confirm
!ach restore ID
!ach restore ID confirm
!ach undo
!ach history app=620 favorite --oldest
!ach history --errors
!ach history export
!ach archive
```

Les ID comportent 32 caractères hexadécimaux sans tirets. Filtrez l’historique par jeu, date, portée, type ou erreur. Inspectez la sauvegarde et comparez des portées identiques. Le téléchargement de page se limite aux résultats affichés. Exportez l’historique pour obtenir le journal actif complet.

Les 20 dernières sauvegardes par bot et compte sont conservées tous jeux confondus. Modifications locales et restaurations créent une copie. La suppression est définitive et peut empêcher l’annulation. Restaurer et annuler ne modifient que les données locales. Les types et valeurs brutes Steam servent à la comparaison, sans retour arrière sur Steam.

```text
config/ASFAchievementManager/<SteamID64>/<SHA256(bot)>/state.json
config/ASFAchievementManager/automatic/
```

Conservez ces dossiers sur un volume persistant à accès restreint. Le nom du bot détermine le chemin. Ne partagez pas un dossier entre plusieurs processus ASF. Placez une copie JSON fiable sous le nom `import.json` dans le dossier du bot. L’import vérifie version, compte, bot et portée puis enregistre une copie. Les fichiers ne sont pas signés. La restauration est distincte.

Pour une récupération locale complète, arrêtez ASF, sauvegardez le dossier actuel séparément, extrayez une archive vérifiée dans le dossier vide du bot correspondant et redémarrez. Les exports et anciens ZIP sont exclus. Surveillez l’espace libre et la limite de 32 Mio par fichier JSON. Un disque plein peut empêcher la journalisation des erreurs.

## SteamKit et écriture sur Steam

**Expérimental.** Le gestionnaire utilise la session du bot sans client de bureau ni clé éditeur. Autorisez uniquement les jeux voulus. Si IPC est actif, définissez un mot de passe. Redémarrez ASF et vérifiez la compatibilité avant une modification.

`ClientStoreUserStats2` est un message interne du protocole. Valve ne garantit pas son acceptation pour tous les jeux. Consultez `!ach bot Demo support 620`, puis comparez `!ach bot Demo list 620` et `!ach bot Demo stats 620`. Un champ proposé peut encore être refusé.

```json
{
  "ASFAchievementManager": {
    "Enabled": true,
    "SteamKitApps": [620]
  }
}
```

Sélectionnez jusqu’à 100 succès compatibles de même état ou saisissez jusqu’à 50 valeurs statistiques. Les champs vides restent inchangés. Vérifiez les valeurs actuelles et cibles. Confirmez uniquement pour envoyer les changements à Steam. L’aperçu dure deux minutes et dépend du bot, du compte, du canal et du jeu.

```text
!ach support 123456
!ach unlock 123456 WIN FIRST
!ach reset 123456 WIN
!ach setstat 123456 3 14 4 25
!ach bot QA confirm <Code>
```

Le plugin vérifie schéma binaire, CRC, version, valeurs brutes, limites, `maxchange` et `incrementonly`. Il conserve les autres bits et exclut les champs protégés, contrôlés par le serveur, groupés ou inconnus et les taux moyens. Seuls Int32 et les Float finis sont pris en charge ici. Steam décide de l’acceptation.

Avant écriture, les données actualisées doivent correspondre à l’aperçu. Le plugin enregistre une copie et une entrée en attente, puis relit Steam sans cache. Des modifications partielles sont possibles. Sans confirmation, vérifiez Steam et l’historique avant tout nouvel essai. Aucun renvoi automatique ni annulation Steam.

### Diagnostic et Portal 2

Dans Statistiques, comparez `Player.GetUserStats` et `ClientGetUserStats`. Les définitions ne prouvent pas la présence de valeurs. Portal 2 peut afficher 118 champs sans données. Un ID manquant déclenche une seconde requête. Des réponses vides peuvent entraîner une requête minimale et des contrôles CRC. Seuls les résultats cohérents avec schémas et CRC concordants complètent les valeurs brutes.

Une valeur inconnue ne vaut pas nécessairement zéro. Les estimations locales et la progression globale ne prouvent pas qu’un champ est modifiable. La simulation de Wake Up Call n’envoie rien. Les deux exceptions indépendantes exigent l’App ID 620. Gardez-les désactivées en cas de doute.

- `AssumeZeroForPortalWake` — À 0/51 avec réponses vides concordantes et contrôles validés, le premier déblocage vise le champ 0, bit 1. **Le bit 0 non attribué peut être perdu. Une sauvegarde ne récupère pas une valeur inconnue.**

- `AssumeZeroForPortalMissingBlocks` — Exige une valeur brute concordante du champ 0, une répartition 31/20, des cibles non protégées et une progression cohérente.

### Mode éditeur

Réservé au serveur de confiance de l’éditeur. Ne diffusez jamais les clés dans ASF.json, le chat ou le tableau de bord. Définissez les variables serveur et redémarrez. Une entrée par application, bot et SteamID64 avec noms API explicites, sans joker. La politique ne confère aucun droit Steam.

`ASFAM_PUBLISHER_POLICY`

```json
[{"App":123456,"Bot":"QA","SteamId64":"76561198000000000","Achievements":[],"Statistics":["score"]}]
```

Fournissez le secret autorisé via `ASFAM_PUBLISHER_KEY_<AppID>`. Une liste de succès non vide exige deux valeurs uint32 distinctes validées par l’éditeur pour `UnlockValue` et `ResetValue`. Sinon laissez la liste vide. Les statistiques acceptent les entiers de 0 à 2147483647. Les tests éditeur utilisent des réponses simulées.

## Interface IPC d’ASF

Le mot de passe reste en mémoire dans l’onglet jusqu’au rechargement. HTTP expose identifiants et commandes. Limitez l’accès aux appareils de confiance. Pour HTTPS, utilisez un certificat fiable sur le proxy inverse, transmettez Host et le protocole d’origine, limitez la confiance d’ASF au proxy et bloquez l’accès HTTP externe direct. Vérifiez le protocole dans les paramètres. L’écriture des statistiques via le web exige HTTPS ou une connexion locale en boucle.

IPC donne un accès administratif à tous les bots, y compris via `/Api/Command`. Protégez tout le serveur. Dans NGINX Proxy Manager, transmettez `Host`, `X-Forwarded-For` et `X-Forwarded-Proto`. Encodez le nom du bot comme un seul segment d’URL. Consultez `/swagger/ASF/swagger.json` et le [guide IPC d’ASF](https://github.com/JustArchiNET/ArchiSteamFarm/wiki/IPC).

```text
/Api/ASFAchievementManager
Authentication: <IPCPassword>
Content-Type: application/json
X-ASFAM-Request: 1
```

Transmettez le mot de passe ASF dans Authentication. L’en-tête supplémentaire identifie les requêtes POST intentionnelles sans les authentifier. Lisez `Success`, `Message` et `Result`. Utilisez l’identifiant du compte sous forme de chaîne fourni par Bots. Les listes contiennent Page, Size, Total et Items. Pour les succès, la page figure dans Results avec Unlocked et Unknown.

```text
GET /Settings
GET /Bots
GET /Bots/{bot}/Dashboard
GET /Bots/{bot}/Games?q=Portal&sort=time
GET /Bots/{bot}/Games/{app}
GET /Bots/{bot}/Games/{app}/{area}
GET /Bots/{bot}/History?app=620&q=favorite
GET /Bots/{bot}/Backups?app=620
GET /Bots/{bot}/Games/{app}/Permissions
{area} = Achievements | Statistics | Local | Times | Profiles
```

Combinez recherche et filtres. Maximum de 100 résultats par page. Utilisez les valeurs ci-dessous sans les traduire.

```text
page=1&size=25
Games: sort=name|time|favorites
Achievements: q, filter=all|hidden|visible|unlocked|locked|unknown|favorites
  sort=default|name|time|api|rare|common
  rarity=all|ultra|rare|normal|common|missing
  visibility=all|visible|hidden
  scope=all|base|dlc
History, Backups: q, app, days=0|1|7|30|90, scope=all|bot|game, filter=latest|oldest
History: filter=errors, kind=all|steam|local|linked|changes
Backups: kind=all|manual|auto|steam-before|import, inspect=<ID>
```

### POST

Envoyez les arguments sans préfixe, nom d’action ni mot confirm final. L’exemple ajoute le jeu aux favoris locaux. Remplacez le compte fictif. Prévisualisez la restauration et l’annulation puis confirmez avec l’ID retourné. Confirmez explicitement les imports et suppressions de profils ou de sauvegardes.

```text
POST /Bots/{bot}/Operations/favorite
```

```json
{"SteamId64":"76561198000000000","Arguments":["620","on"],"Confirm":false}
```

```text
POST /Bots/{bot}/Operations/{actionName}
  favorite, watch, time, profile, backup, backup-delete, archive,
  compare, export, history-export, import, restore, undo
POST /Bots/{bot}/Games/{app}/Steam/{operation}
  unlock, reset, setstat, confirm
POST /Bots/{bot}/Games/{app}/Order
POST /Bots/{bot}/Games/{app}/Automatic/{actionName}
```

Pour Steam, omettez l’App ID dans Arguments. Pour confirm, transmettez uniquement le ticket reçu avec Confirm=true. Order est en lecture seule et reçoit un tableau JSON d’ID de profils sous forme de chaînes. Automatic accepte 2048 octets. Pour modifier la file, indiquez le jeu actif dans l’URL et le jeu en attente dans Arguments.

| Automatic | Arguments | Confirm |
| --- | --- | --- |
| preview | `["<SteamID64>", "<SteamID64>"]` | false |
| start | `["<Ticket>"]` | true |
| status, pause, stop | `[]` | false |
| resume, stopQueue | `[]` | true |
| earlier, later, remove | `["<AppID>"]` | true |

L’aperçu renvoie Position et BehindApp. Si un plan existe, start ajoute le jeu à la file. Le statut comprend Waiting. Réservez stop à un plan individuel. Pour consulter le statut, remplacez la valeur fictive par votre SteamID64.

```json
{"SteamId64":"<SteamID64>","Arguments":[],"Confirm":false}
```

## Dépannage

- **400 / 401 / 403** — Vérifiez arguments, connexion, en-têtes, droits et protocole. **404 / 409 / 504** — Vérifiez nom du bot, session et délai. Actualisez Bots après un changement de compte.

- Le tableau de bord contrôle IPC toutes les 15 secondes. Si les versions diffèrent, rechargez et reconnectez-vous. Vérifiez les doublons de DLL et les fichiers web périmés. Les lectures automatiques sont retentées après 5, 10 et 20 secondes. Un délai dépassé ne prouve pas l’échec d’une écriture.

- Pour désinstaller, terminez les plans inutiles, arrêtez ASF et retirez uniquement le dossier du plugin. Sauvegardez séparément configuration et données.

## Compilation et tests

Dans une copie neuve, utilisez PowerShell 7.3+, le SDK .NET 11 et Node.js. Le script vérifie l’archive ASF et protège le dossier .host existant. Le test facultatif sous Windows utilise Edge, deux bots désactivés et des données simulées. Exécutez-le sans identifiants éditeur de production.

```powershell
.\Get-ASF.ps1
dotnet restore --source https://api.nuget.org/v3/index.json
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
node Tests/languages.cjs
```

**Windows · Edge**

```powershell
npm install --prefix Tests --no-save --package-lock=false playwright-core@1.56.1
.\Tests\Test-Ipc.ps1 -Dotnet dotnet -Browser -SteamKit
```
