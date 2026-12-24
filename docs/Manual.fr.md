# Exadious Achievement Manager · Guide

[English](Manual.md) · [Deutsch](Handbuch.md) · [Русский](Manual.ru.md) · **Français**

[README](../README.fr.md) · [Historique des versions](../CHANGELOG.fr.md) · [ZIP 1.1.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.1.0/Exadious-Achievement-Manager-1.1.0.zip)

## Présentation

La **version 1.1.0** pour ArchiSteamFarm 7.0.0.12 et .NET 11 gère les jeux, succès et statistiques des bots ASF via un tableau de bord, des commandes et une interface IPC.

Parcourez la bibliothèque, repérez les succès rares et vérifiez les changements avant validation. Les plans s’exécutent dans ASF même après fermeture du navigateur.

| Bibliothèque | Automatisation | Gestion |
| --- | --- | --- |
| Recherche instantanée, vignettes et listes | Plusieurs jeux par bot | Sauvegardes et historique |
| Progression et rareté | Pause et reprise | Profils et notifications |

> [!IMPORTANT]
> [Télécharger le ZIP 1.1.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.1.0/Exadious-Achievement-Manager-1.1.0.zip) · [Historique des versions](../CHANGELOG.fr.md) · [Compiler les sources](#compilation-avec-powershell)
>
> [Migration vers EXAAchievementManager](#migration-vers-exaachievementmanager)

## Démarrage rapide

1. Avant la mise à jour, arrêtez ASF et sauvegardez le dossier du plugin et tout le dossier `config/` en dehors de `plugins`.
2. Extrayez `Exadious-Achievement-Manager-1.1.0.zip` dans un sous-dossier dédié de `plugins` avec la DLL à côté de `www`. Retirez les anciennes copies du chemin de recherche. Laissez configuration, fichiers des bots et plans en place.
3. Démarrez ASF et cherchez `Exadious Achievement Manager 1.1.0.0 loaded` dans le journal. Vérifiez aussi avec `!ach version`.
4. Avec IPC activé, ouvrez le [tableau de bord](http://localhost:1242/EXAAchievementManager/) sur la machine ASF. Pour Docker ou un NAS, utilisez l’hôte et le port IPC publiés. Saisissez le mot de passe IPC si nécessaire.
5. Sélectionnez un bot connecté. Dans **Jeux**, recherchez un titre ou un App ID, ouvrez le jeu et consultez **Succès** et **Statistiques**. Ces étapes ne déclenchent aucune écriture Steam. Les plans approuvés peuvent reprendre à la connexion.

## Nom et compatibilité

La gamme suit le modèle **Exadious + fonction**. **Exadious Achievement Manager** apparaît dans ASF, le tableau de bord, la réponse de version, les propriétés du fichier et le champ `Name` de `Settings`. Adaptez les intégrations qui comparent l’ancien nom sous forme de texte.

| Identifiant | Rôle |
| --- | --- |
| `EXAAchievementManager.dll` | DLL · 1.1.0 |
| `EXAAchievementManager` | Clé ASF.json et dossier de données sous config |
| `/EXAAchievementManager/` | Dashboard · 1.1.0 |
| `/Api/EXAAchievementManager` | IPC · 1.1.0 |
| `ach`, `X-ASFAM-Request`, `ASFAM_PUBLISHER_POLICY` | Commandes, en-tête de requête et configuration facultative de l’éditeur |

## Migration vers EXAAchievementManager

> [!IMPORTANT]
> L’ancienne clé et l’ancien dossier restent reconnus indépendamment. Si les deux clés ou les deux dossiers existent, le plugin se désactive. Identifiez la copie à jour avant de continuer.

1. Arrêtez ASF. Sauvegardez tout le dossier config et l’ancien plugin hors de l’installation ASF. Conservez les noms des bots.
2. Retirez l’ancien plugin du chemin de recherche. Ne chargez jamais les deux DLL. Extrayez le nouveau ZIP pour obtenir ces chemins — `plugins/EXAAchievementManager/EXAAchievementManager.dll`, `plugins/EXAAchievementManager/www/index.html`.
3. Si présent, renommez tout le dossier de données avec les sauvegardes, l’historique et la file — `config/ASFAchievementManager/` → `config/EXAAchievementManager/`.
4. Dans `config/ASF.json`, renommez uniquement la clé existante. Conservez les valeurs et autorisations. `"ASFAchievementManager"` → `"EXAAchievementManager"`.
5. Mettez à jour les favoris, les règles du proxy et les clients API — `/EXAAchievementManager/`, `/Api/EXAAchievementManager`.
6. Redémarrez ASF, rechargez la page et vérifiez `!ach version`, les sauvegardes et la file. Les tâches confirmées peuvent reprendre à la connexion du bot.

Avant tout retour en arrière, rétablissez les anciens noms. Conservez les noms des bots car ils déterminent les chemins de stockage. Pour revenir en arrière, arrêtez ASF et réinstallez la version précédente. Vérifiez Steam avant de restaurer un ancien plan. Les sauvegardes locales n’annulent pas les modifications Steam.

## Configuration de la version 1.1.0

Les cinq options figurent dans `EXAAchievementManager` du fichier ASF.json global. Sans cette section, les valeurs par défaut s’appliquent. Clés inconnues, types incorrects et App ID invalides ou en double désactivent la section et le plugin.

| Option | Par défaut | Effet |
| --- | --- | --- |
| Enabled | true | Active le plugin |
| LogBotEvents | false | Journalise les inscriptions des bots |
| SteamKitApps | aucune | App ID positifs distincts autorisés pour les écritures expérimentales SteamKit |
| AssumeZeroForPortalWake | false | Première initialisation expérimentale de Portal 2 |
| AssumeZeroForPortalMissingBlocks | false | Initialisation expérimentale des champs de bits manquants de Portal 2 |

Pour lire Steam sans écrire, laissez la liste vide et omettez la politique éditeur. Si IPC est actif, les écritures SteamKit exigent un mot de passe IPC. HTTP transmet mot de passe et commandes en clair. Limitez l’accès aux appareils de confiance. Modifier les statistiques sur le web exige HTTPS ou une connexion en boucle locale. Autoriser une application ne garantit pas la prise en charge de tous les champs.

## Utilisation

| Page | Tâche |
| --- | --- |
| Tableau de bord | Bibliothèque ou progression du jeu et activité sur 7 ou 30 jours |
| Bots | Vérifier le compte, la connexion et la cible avant toute action |
| Jeux | Recherche instantanée, favoris, durée de jeu, liste et vignettes |
| Succès | Vérifier détails, rareté mondiale, filtres et sélection avant de confirmer les modifications autorisées |
| Statistiques | Examiner valeurs, types et diagnostic, suivre des champs et vérifier les valeurs cibles |
| Gestion du temps | Notes horaires locales. Impossible d’antidater un succès Steam |
| Automatisation | Vérifier étapes confirmées, temps restant et jeux suivants, suspendre ou reprendre |
| Historique | Consulter opérations, erreurs et sauvegardes liées, exporter en JSON |
| Sauvegardes | Vérifier, comparer, restaurer ou supprimer jusqu’à 20 copies par bot et compte |
| Profils | Charger, renommer ou supprimer des sélections |
| Paramètres | Langue, affichage, accueil, période des graphiques et notifications |

## Exploitation et dépannage

- **Redémarrage ou pause planifiée.** Montez `config/EXAAchievementManager/automatic` sur un volume persistant accessible en écriture. Le temps restant est enregistré toutes les 30 secondes pendant l’attente. Steam est vérifié à la connexion. Après une pause manuelle, cliquez sur **Reprendre**. **Arrêter** termine la tâche.
- **Vérifier la reprise.** Comparez bot, App ID, étapes confirmées et prochain succès. Vérifiez les avis d’interruption et de reprise sous la cloche puis le décompte. Le navigateur peut être fermé.
- **Écriture incertaine.** Vérifiez Steam, l’historique et la sauvegarde avant tout nouvel essai. Une valeur inconnue ne vaut pas nécessairement zéro.
- **IPC déconnecté ou version incorrecte.** Vérifiez journal ASF, port, chemin, mot de passe et installations en double. Rechargez et reconnectez-vous après mise à jour. Les liens directs priment sur la page d’accueil.
- **Langues et stockage.** Le tableau de bord propose allemand, anglais, russe et français et traduit les états connus. Contenu Steam, diagnostics, réponses ASF et messages serveur inconnus peuvent conserver leur langue initiale. Un stockage bloqué limite les préférences à l’onglet. Les formats de date et tailles de page invalides reprennent leurs valeurs par défaut.
- **Désinstallation.** Terminez les tâches si nécessaire. Arrêtez ASF et retirez uniquement le dossier du programme de `plugins`. Sauvegardez séparément données et configuration. Avant de redémarrer après réinstallation, vérifiez les données.

## Référence des fonctions

L’[historique](../CHANGELOG.fr.md) détaille les changements par version.

### Préférences personnelles

Les paramètres sont enregistrés immédiatement dans ce navigateur pour cette adresse. La page d’accueil s’applique sans page précisée. Les liens directs comme `#automation` sont prioritaires.

- Choisissez Tableau de bord, Jeux, Automatisation, Bots ou Historique comme accueil. Le choix liste ou vignettes est commun aux paramètres et à la bibliothèque.
- Choisissez 7 ou 30 jours par défaut. Le sélecteur du tableau de bord modifie la période pour la session.
- Réglez espacement, montagne et animations. La réduction des animations du système reste active.
- Combinez format de date, horloge sur 12 ou 24 heures et heure locale ou UTC. L’aperçu est immédiat.

Confirmez la réinitialisation pour restaurer les valeurs locales par défaut, dont langue, thème et alertes. Statut de lecture, données Steam, files et configuration ASF sont conservés.

### Notifications

La cloche affiche les 50 derniers événements automatiques du bot choisi, les plus récents en premier. Le plan les conserve même si le tableau de bord est fermé. Les déblocages confirmés se distinguent des succès déjà obtenus. Les anciens plans démarrent sans notifications.

Le filtre important affiche erreurs, interruptions et fins de jeu. Tout marquer comme lu inclut les éléments filtrés. Le navigateur mémorise la lecture par bot et compte. Dans Paramètres → Alertes temporaires, choisissez toutes, importantes uniquement ou désactivées. La cloche reste accessible. Les alertes apparaissent à la prochaine actualisation du tableau ouvert, sans envoi externe ni autorisation push.

### Mettre plusieurs jeux en file

Chaque bot accepte une série. Ouvrez un jeu via **Automatisation → Ajouter un jeu** et examinez le plan dans **Succès → Legit Game Unlock**. Seule la confirmation ajoute le jeu. Chacun exige une autorisation dans `SteamKitApps`, des états connus et des champs de bits enregistrés. Hors Portal 2, fournissez deux à cinq profils publics complets.

Déplacez ou retirez les jeux en attente sans changer le délai en cours. Après la dernière confirmation, le plan suivant est enregistré de manière atomique puis vérifié sur Steam. Les succès obtenus sont ignorés et la première étape restante attend son propre délai. La pause manuelle persiste pour toute la série après redémarrage. Une erreur bloquante suspend la suite. Videz la file avant de replanifier. **Arrêter toute la file** termine la tâche active et retire tous les jeux en attente.

Avant de revenir à une version antérieure, sauvegardez le dossier des plans et vérifiez la compatibilité des jeux en attente.

L’aperçu IPC contient `BehindApp` et `Position`. Si un plan est actif ou suspendu, `start` ajoute le jeu confirmé. Pour le jeu actif, `status` renvoie `Waiting` avec ID, noms, nombres d’étapes et délais minimaux en secondes. Adressez `earlier`, `later` et `remove` au jeu actif avec pour seul argument l’ID du jeu en attente et `Confirm=true`. Utilisez `stopQueue` avec une liste vide et `Confirm=true`. Réservez `stop` aux plans individuels.

### Filtres des sauvegardes et de l’historique

Filtrez par portée, type et période écoulée de 24 heures ou de 7, 30 ou 90 jours. Les totaux couvrent toutes les entrées actives et le compteur tient compte des filtres. Recherchez un ID de sauvegarde pour retrouver ses événements. La recherche inclut les valeurs avant et après.

**Vérifier la sauvegarde** lit une copie enregistrée, contrôle structure, version, compte et cohérence avec l’index puis résume son contenu. Ce contrôle ne prouve pas l’authenticité cryptographique et ne lance ni restauration ni requête Steam. Comparez deux copies de même portée. À 20 entrées, la prochaine à expirer est signalée.

**Page en JSON** télécharge les résultats affichés dans le navigateur. **Exporter tout l’historique** enregistre les événements actifs sans filtre dans le dossier du bot ASF. Les anciens fichiers `history-*.json` y restent séparés et exclus du ZIP.

Les requêtes IPC `Backups` et `History` acceptent `q`, `app`, `days=0|1|7|30|90`, `scope=all|bot|game` et `filter=latest|oldest`. L’historique accepte aussi `filter=errors` et `kind=all|steam|local|linked|changes`. Les sauvegardes proposent `kind=all|manual|auto|steam-before|import` et le contrôle individuel avec `Backups?inspect=<ID>`.

### Tableau de bord et graphiques

Consultez le nombre de jeux, les heures Steam connues, les favoris locaux et les sauvegardes. Ouvrez directement les cinq jeux les plus joués. Les barres sont proportionnelles au temps maximal.

Sans jeu, l’anneau représente la bibliothèque et la chronologie compte les événements locaux conservés, erreurs comprises. Avec un jeu, l’anneau indique les succès débloqués, verrouillés et inconnus. Les barres utilisent la date Steam des succès encore débloqués. Les entrées sans date sont séparées et les succès réinitialisés disparaissent des totaux passés.

Basculez localement entre 7 et 30 jours UTC, aujourd’hui compris. Touchez, ciblez au clavier ou survolez une barre pour le total journalier. `Dashboard?app=620` renvoie les agrégats de Portal 2. Sans App ID, aucune liste individuelle de succès n’est demandée.

### Détails et rareté

Dans Succès, **Détails** affiche taux mondial, ID API, visibilité, DLC, heure, source du statut et favori. La recherche inclut les descriptions. Le tri par taux place les inconnus en dernier.

Seul l’App ID est envoyé à [ISteamUserStats.GetGlobalAchievementPercentagesForApp](https://partner.steamgames.com/doc/webapi/ISteamUserStats#GetGlobalAchievementPercentagesForApp). Le cache dure une heure après succès et une minute pour une réponse vide ou un échec. Les inconnus ont leur filtre. Les seuils de 1 %, 10 % et 50 % concernent uniquement l’affichage. Les taux n’influencent pas l’automatisation.

IPC des succès accepte aussi `rarity=all|ultra|rare|normal|common|missing`, `visibility=all|visible|hidden`, `scope=all|base|dlc` et `sort=rare|common`. Utilisez `rarity=all` pour tous les taux. Les filtres concernent la vue courante, y compris **Tous les résultats**. Les profils enregistrent le filtre principal et la sélection réelle.

### Vues de la bibliothèque

Les vignettes adaptatives sont la vue initiale. Cliquez partout sur la vignette pour ouvrir le jeu. La liste conserve recherche, tri et page. Le navigateur mémorise la vue.

Pendant la reprise, le tableau affiche la vérification Steam, bloque une seconde reprise et actualise l’état local toutes les deux secondes. La première entrée et le compte à rebours partagent le même délai. Les détails ouverts et le défilement persistent entre étapes dans Automatisation.

### Commandes d’automatisation

Un plan actif par bot. **Automatisation** affiche les secondes restantes selon le dernier relevé, la fin au plus tôt et les étapes confirmées par Steam. Les succès acquis sont pris en compte à la reprise et au contrôle suivant. L’historique date les contrôles. Seul le compteur subsiste pour les anciennes versions. Le tableau ouvert signale la fin pour le bot sélectionné.

**Pause** conserve le délai restant même après reconnexion ou redémarrage. **Reprendre** exige confirmation et nouvelle vérification Steam. Arrêter termine définitivement le plan. `pause` et `resume` prennent une liste vide. Seule la commande `resume` exige `Confirm=true`.

## Compilation avec PowerShell

Installez le SDK .NET 11. Pour privilégier le SDK local du dossier courant, exécutez `$env:PATH = "$PWD\.sdk;$env:PATH"`.

```powershell
# Une fois dans une copie neuve
.\Get-ASF.ps1
dotnet restore --source https://api.nuget.org/v3/index.json
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
node Tests/languages.cjs
```

Get-ASF.ps1 vérifie la somme SHA-256 de la distribution générique officielle et l’extrait dans .host sans écraser un dossier existant. Le modèle local et les sources ASF sont inutiles.

## Installation

1. Arrêtez ASF et créez `plugins/EXAAchievementManager` dans son répertoire.
2. Depuis `Plugin/bin/Release/net11.0/`, copiez-y `EXAAchievementManager.dll` et tout le dossier `www` ou extrayez le ZIP directement dans `plugins/EXAAchievementManager/`.
3. Si nécessaire, fusionnez la section suivante avec `config/ASF.json` en conservant les autres paramètres.
4. Démarrez ASF et recherchez `Exadious Achievement Manager` dans le journal. Si la journalisation est active, chaque bot chargé est identifié par son nom.

```json
{
  "EXAAchievementManager": {
    "Enabled": true,
    "LogBotEvents": true
  }
}
```

Sans cette section, la détection est active et les noms ne sont pas journalisés. Respectez la casse. Les options inconnues ou invalides désactivent la détection avec avertissement. Redémarrez après modification.

## Architecture et limites

Basé sur le [modèle officiel](https://github.com/JustArchiNET/ASF-PluginTemplate/tree/729432004d9a1c922a819e4006358bb9d664835c) et les [interfaces ASF](https://github.com/JustArchiNET/ArchiSteamFarm/tree/7.0.0.12/ArchiSteamFarm/Plugins/Interfaces). La bibliothèque référence la DLL hôte compilée plutôt que le sous-module source. La compilation ne touche pas aux installations actives. Aucune mise à jour automatique du plugin.

IPlugin fournit Name, Version et OnLoaded. IASF.OnASFInit lit la configuration globale. IBot.OnBotInit et OnBotDestroy gèrent les instances dans BotService, adapté aux accès concurrents. List() actualise noms, SteamID64 et connexion à chaque appel. Un ID inconnu vaut null. Les bots désactivés peuvent être chargés. Liste accessible par commandes et IPC.

## Commandes de consultation

Les commandes visent le bot contacté. Seuls Master et Owner reçoivent une réponse. Omettez le préfixe du chat dans la console ASF. Le jeu 620 de l’exemple doit être dans la bibliothèque pour les détails.

| Commande du chat | Résultat |
| --- | --- |
| `!ach help` | Syntaxe |
| `!ach games 2` | Liste alphabétique, deuxième page |
| `!ach games time` | Minutes jouées par ordre décroissant |
| `!ach search Portal 2` | Titre partiel sans distinction de casse |
| `!ach search Portal --page 2` | Deuxième page des résultats |
| `!ach search 620` | App ID exact ou titre partiel |
| `!ach game 620` | Jeu, durée et éventuelle mention DLC |
| `!ach list 620` | Progression et succès débloqués, verrouillés et inconnus |
| `!ach stats 620` | Statistiques reçues avec type et valeur |

Ajoutez un numéro de page à partir de 1 à games, list ou stats pour huit résultats par page. La mention DLC ne prouve pas la possession. La progression utilise les définitions reçues et omet le pourcentage si des états sont inconnus. Dates Steam en UTC. Le modèle fournit les références d’icônes pour le web.

## Sources de données et limites

IBotCommand fournit bot et niveau d’accès. `Bot.GetRequiredHandler<SteamUnifiedMessages>()` utilise la session active. Le service Player de SteamKit2 inclus fournit GetOwnedGames, GetGameAchievements, GetUserAchievements et GetUserStats. Ces méthodes peuvent changer. Aucun autre accès ni clé API requis.

Cache mémoire par bot et SteamID de cinq minutes pour la bibliothèque et une minute pour les détails. Une requête par bot et quatre au total en parallèle. Attente maximale de 45 secondes par commande. Les requêtes envoyées peuvent aboutir ensuite.

Le schéma binaire KeyValue distingue Int32, Float et taux moyen. Faute de définition, la valeur brute hexadécimale reste visible. Les champs de bits de succès reconnus sont exclus. Ce canal numérique ne fournit pas de chaînes arbitraires. Les valeurs absentes ne sont pas remplacées par zéro.

xUnit utilise des objets de réponse SteamKit locaux, un schéma binaire de test et des sessions simulées. Le chargement avec bots désactivés ne teste pas les réponses réelles. Avec un bot connecté, utilisez `!ach games` puis `!ach list` et `!ach stats` pour un App ID affiché.

## Gestion locale

Master ou Owner et un bot connecté sont requis pour identifier le compte. Remplacez App ID, API et ID statistique par les valeurs de games, list et stats. Les libellés peuvent différer des ID API.

| Commande du chat | Action |
| --- | --- |
| `!ach favorite 620 on` | Ajouter un jeu aux favoris |
| `!ach favorite 620 WIN on` | Ajouter un succès aux favoris |
| `!ach watch 620 1 on` | Suivre la statistique 1 localement |
| `!ach time 620 WIN 2020-01-02T03:04:05Z` | Noter localement une heure UTC souhaitée |
| `!ach local 620` | Afficher les métadonnées du jeu |
| `!ach favorites` et `!ach recent` | Favoris et App ID récents |
| `!ach profile 620 save Plan hidden WIN` | Enregistrer un profil avec filtre et ID API facultatifs séparés par des espaces |
| `!ach profiles 620` | Afficher les profils et sélections |
| `!ach profile 620 rename Plan Ziele` | Renommer un profil |
| `!ach profile 620 delete Ziele confirm` | Supprimer un profil |

Utilisez `off` à la place de `on` ou de l’heure UTC pour supprimer l’entrée. Noms de 1 à 48 lettres ASCII, chiffres, tirets et traits de soulignement. Filtres enregistrés comme texte sans exécution automatique. Notes et suivis ne modifient pas Steam.

### Sauvegardes et historique

Les 20 dernières sauvegardes par bot et compte couvrent tous les jeux. Chaque création, y compris import, copie automatique ou avant écriture, retire les anciennes copies en excès. Après mise à jour, les fichiers excédentaires restent jusqu’à la prochaine copie. Archivez avant mise à jour avec `!ach archive` si nécessaire.

**Sauvegardes → Supprimer** efface définitivement une copie après confirmation, empêchant sa restauration et parfois l’annulation. Historique, archives, exports, sauvegardes Steam et plans sont conservés.

| Commande du chat | Action |
| --- | --- |
| `!ach backup 620` | Sauvegarder les données actualisées du jeu, succès et statistiques avec les champs locaux |
| `!ach backup` | Sauvegarder toutes les métadonnées locales et l’historique du bot |
| `!ach backups` | Lister ID, dates UTC, portée et type |
| `!ach backup-delete ID confirm` | Supprimer une copie par ID |
| `!ach compare ID1 ID2` | Comparer champs locaux et instantanés Steam de même portée |
| `!ach export ID` | Exporter une sauvegarde en JSON |
| `!ach import confirm` | Vérifier import.json et enregistrer une nouvelle copie |
| `!ach restore ID` | Prévisualiser les changements |
| `!ach restore ID confirm` | Remplacer les données locales de la portée choisie |
| `!ach undo` | Afficher la dernière modification locale et la commande de confirmation |
| `!ach history app=620 favorite --oldest` | Filtrer par jeu et texte, anciens en premier |
| `!ach history --errors` | Afficher les erreurs consignées |
| `!ach history export` | Exporter tout l’historique actif en JSON |
| `!ach archive` | Créer un ZIP de l’état du bot, de l’historique et des sauvegardes référencées |

Les ID comportent 32 caractères hexadécimaux sans tirets. Ajoutez `--page 2` aux listes, à l’historique ou aux comparaisons. Les changements locaux et restaurations sauvegardent l’état précédent et complètent l’historique. Les instantanés Steam documentent et comparent les types et valeurs brutes sur 32 bits. Une requête Steam échouée interrompt la sauvegarde du jeu.

### Stockage et récupération

Dans le dossier de travail ASF, `config/EXAAchievementManager/<SteamID64>/<SHA256-des-Botnamens>/` contient `state.json` avec nom du bot, SteamID, champs locaux, index des sauvegardes et historique. Renommer un bot change son chemin. Limitez l’accès aux données de compte en clair.

* Placez une sauvegarde JSON exportée fiable sous `import.json` dans le dossier du bot. Import et restauration sont distincts. Version, bot, SteamID et portée du jeu sont vérifiés. Les fichiers ne sont pas signés.
* Pour tout récupérer, arrêtez ASF, sauvegardez le dossier du bot séparément, extrayez un ZIP vérifié dans son dossier vide et redémarrez. Les exports et anciens ZIP sont exclus.
* Les opérations sont séquentielles par compte dans un processus ASF. Ne partagez pas le dossier entre processus. Le remplacement JSON utilise des fichiers temporaires du même dossier. Une interruption avant mise à jour de l’index peut laisser une copie non répertoriée.
* Limite de 32 Mio par JSON, état et historique compris. Gérez exports et ZIP séparément. Surveillez l’espace disque et la taille de state.json. Une corruption ou un disque plein peut empêcher la journalisation des erreurs.

Steam est en lecture seule par défaut. Les modes facultatifs SteamKit et éditeur sont décrits ci-dessous.

## Commandes et IPC ASF

* `!ach help games`, `!ach help local`, `!ach help backup` et `!ach version` affichent la syntaxe ou la version.
* `!ach bots [Seite]` liste les bots accessibles. `!ach bot Demo` indique la connexion. `!ach bot Demo games time` exécute une commande pour Demo sans sélection permanente. Respectez le nom exact. Un Master doit être Master ou Owner sur le bot cible. Owner dispose d’un accès global.
* `!ach info 620 WIN` recherche un ID API ou le nom traduit complet sans distinction de casse.

### Activer IPC

Activez IPC dans ASF.json et définissez un IPCPassword robuste en production. Voir [ASF IPC](https://github.com/JustArchiNET/ArchiSteamFarm/wiki/IPC) pour les adresses d’écoute et l’authentification. Le contrôleur suit les règles ASF. Sans mot de passe, ASF autorise notamment la boucle locale. IPC donne un accès administratif à tous les bots sans autre connexion Steam ni rôles supplémentaires.

Base `/Api/EXAAchievementManager`. Envoyez l’en-tête `Authentication` si un mot de passe est défini. La réponse contient `Success`, `Message` et en cas de succès `Result`. SteamID64 est une chaîne ou null. OpenAPI figure sous `/swagger/ASF/swagger.json`. Encodez le nom du bot en un seul segment URL.

| Chemin GET relatif | Contenu |
| --- | --- |
| `/Settings` | Version et capacités sans secrets |
| `/Bots` | Nom, SteamId64 et état de connexion |
| `/Bots/{bot}/Dashboard` | Jeux locaux, favoris, état des copies et dernières actions |
| `/Bots/{bot}/Games?q=Portal&sort=time` | Recherche et tri name ou time |
| `/Bots/{bot}/Games/{app}` | Détails du jeu |
| `/Bots/{bot}/Games/{app}/{area}` | Achievements, Statistics, Local, Times ou Profiles |
| `/Bots/{bot}/History?app=620&q=favorite` | Historique local |
| `/Bots/{bot}/Backups?app=620` | Aperçu des sauvegardes |

Listes par bot avec `page=1&size=25`, maximum 100 résultats. La réponse contient Page, Size, Total et Items. Achievements ajoute les totaux Unlocked et Unknown avec la page dans Results. Combinez q et filter. Times contient uniquement les notes locales. Achievements fournit les dates Steam. Options — Achievements filter=all, hidden, visible, unlocked, locked, unknown, favorites. Achievements sort=default, name, time, api. Games sort=favorites. History filter=latest, oldest, errors.

### Actions locales

`POST /Api/EXAAchievementManager/Bots/{bot}/Operations/{actionName}` attend du JSON et `X-ASFAM-Request: 1` pour signaler une requête intentionnelle. ASF assure l’authentification. Exemple favorite pour le jeu 620 avec le SteamID64 du bot choisi dans /Bots.

```json
{"SteamId64":"76561198000000000","Arguments":["620","on"],"Confirm":false}
```

Arguments contient les arguments sans préfixe ni nom d’action. Résultat dans Result.Message. Les commandes ASF arbitraires sont bloquées. Opérations autorisées — watch, time, profile, backup, backup-delete, archive, compare, export, history-export, import, restore, undo.

* restore avec ID et Confirm=false prévisualise les changements. Le même ID avec Confirm=true restaure les champs locaux.
* undo sans arguments fournit aperçu et ID. Confirmez avec ce seul ID et Confirm=true.
* import sans arguments et profile avec AppID, delete et nom du profil exigent Confirm=true. N’ajoutez pas confirm dans Arguments.
* HTTP 400 saisie incorrecte, 401/403 authentification selon ASF, 404 bot inconnu, 409 hors ligne, 504 délai dépassé. Un changement d’ID du compte bloque l’exécution.

### Test d’intégration IPC sous Windows

Après compilation Release, lancez `.\Tests\Test-Ipc.ps1 -Dotnet .\.sdk\dotnet.exe` sous PowerShell 7.3+ ou omettez le paramètre pour un SDK global. ASF-generic.zip vérifié fournit un hôte isolé dans Tests/bin avec deux bots désactivés, un mot de passe aléatoire et un port local dynamique. Tests de l’authentification, des erreurs, du routage et d’OpenAPI. Journaux et fichiers restent dans le dossier ignoré. xUnit simule les lectures Steam réussies.

## Interface web

Après redémarrage avec IPC actif, ouvrez [Exadious Achievement Manager](http://localhost:1242/EXAAchievementManager/) et adaptez le port ou PathBase. IWebInterface sert www sans serveur séparé. Base API /Api/EXAAchievementManager. Sur mobile, menu en haut à gauche.

1. Saisissez le mot de passe IPC si demandé. Il reste en mémoire dans l’onglet jusqu’au rechargement. Fichiers statiques publics, données et actions protégées par ASF. Utilisez HTTPS à distance.
2. Choisissez un compte connecté dans Bots puis un jeu dans Jeux. Le titre en haut ramène à la bibliothèque. Changer de compte efface jeu et sélection.
3. Le tableau affiche activité locale et progression du jeu sans extrapolation à tout Steam. Recherchez, filtrez, triez et sélectionnez sur plusieurs pages. « Tous les résultats » charge des lots de 100. Les profils conservent filtres et ID API. Limites de 5 000 ID et 64 Kio par requête IPC.
4. Consultez et suivez les statistiques localement. Les dates Steam et notes UTC sont séparées. Profils, historique et sauvegardes utilisent le dossier du bot ASF. L’import y lit import.json. Export et archive indiquent le nom du fichier serveur sans téléchargement automatique.
5. Les paramètres enregistrent thème, format de date, fuseau et pagination dans localStorage. Les icônes valides proviennent de cdn.cloudflare.steamstatic.com sans référent, sinon un symbole local apparaît.

### Test du navigateur

Test Windows facultatif avec Node.js, Edge et playwright-core 1.56.1. Depuis la racine, lancez `npm install --prefix Tests --no-save --package-lock=false playwright-core@1.56.1` puis `.\Tests\Test-Ipc.ps1 -Dotnet .\.sdk\dotnet.exe -Browser`. Connexion et vue hors ligne utilisent ASF isolé. Les vues en ligne interceptent IPC dans le navigateur avec des données simulées. Captures dans Tests/bin. Aucun compte réel modifié.

## Mode SteamKit sans clé éditeur (expérimental)

[Steam Achievement Manager](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.API/Client.cs) utilise la session du client Steam local dans le contexte du jeu. La [couche intermédiaire](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.API/Wrappers/SteamUserStats013.cs) appelle les fonctions natives. Le [gestionnaire](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.Game/Manager.cs) applique SetAchievement, ClearAchievement ou SetStatValue puis enregistre avec StoreStats. ResetAllStats est indépendant.

ASF ne dispose pas de ce contexte. Via [IBotSteamClient](https://github.com/JustArchiNET/ArchiSteamFarm/blob/7.0.0.12/ArchiSteamFarm/Plugins/Interfaces/IBotSteamClient.cs) le plugin enregistre un gestionnaire SteamKit2 dans la session du bot et utilise les [messages du protocole](https://github.com/SteamTracking/Protobufs/blob/master/steam/steammessages_clientserver_userstats.proto) ClientStoreUserStats2 et ClientStoreUserStatsResponse de la bibliothèque fournie. Valve ne garantit ni cette API d’écriture pour tout jeu ni l’acceptation des requêtes ASF. Aucun nouvel essai automatique après refus ou absence de confirmation.

### Activation

Désactivé par défaut. Complétez la section existante de config/ASF.json. L’AppID 620 est un exemple sans garantie de prise en charge. La liste concerne tous les bots chargés. Utilisez uniquement vos comptes et les jeux autorisant ces modifications.

```json
{
  "EXAAchievementManager": {
    "Enabled": true,
    "SteamKitApps": [620]
  }
}
```

Redémarrez ASF. Une liste absente ou vide désactive le mode. IPC actif exige IPCPassword. Les succès autorisés sont modifiables par HTTP sans autre configuration du transport. Les statistiques exigent HTTPS ou une boucle locale. SteamKit prime sur les réglages éditeur communs. Aucun basculement automatique en cas d’erreur.

1. En tant que propriétaire ASF, vérifiez le schéma avec `!ach bot Demo support 620`. Les candidats affichés ne garantissent aucun droit d’écriture Steam. `!ach bot Demo list 620` et `!ach bot Demo stats 620` donnent les identifiants.
2. Demandez un aperçu avec `!ach bot Demo unlock 620 WIN`, `!ach bot Demo reset 620 WIN` ou `!ach bot Demo setstat 620 3 14 4 1.25`. Valeurs fictives. Pour les statistiques, indiquez après l’AppID les paires StatID/valeur. Utilisez le point décimal pour Float. Seuls les succès nommés sont réinitialisés. Aucun reset global.
3. Seul `!ach bot Demo confirm <Code>` envoie la demande. Le code est valable deux minutes dans le même canal. Les pages Succès et Statistiques proposent aussi aperçu et confirmation. Vérifiez l’état avant de confirmer. Une réinitialisation peut effacer la date Steam d’origine.
4. En cas d’erreur, vérifiez l’historique et Steam. Après expiration du délai, le résultat reste inconnu. Certains champs peuvent changer malgré un refus partiel.

### Contrôles et limites

* L’expéditeur et la cible utilisent le SteamID de la session du bot. Aucune seconde connexion, aucun client de bureau ni clé éditeur requis.
* Schéma binaire, CRC et valeur brute actuelle requis. Champs protégés, liés au serveur ou sans correspondance, succès groupés et taux moyens exclus. Pour Int32 et Float finis, les limites définies, maxchange et incrementonly sont vérifiés. Steam décide.
* Seuls les StatID concernés sont transmis. Seuls les bits sélectionnés changent dans la valeur actuelle. Les autres sont préservés. Un changement de version des statistiques invalide l’aperçu.
* Sauvegarde JSON avant envoi. Contrôles sur AppID, TargetJobID, EResult, données obsolètes et champs refusés. Le bot relit l’état cible. Le succès exige une réponse correspondante et la valeur cible vérifiée. L’annulation locale laisse Steam intact.
* Test avec statistiques fictives et bots désactivés. Lancez `.\Tests\Test-Ipc.ps1 -Dotnet .\.sdk\dotnet.exe -Browser -SteamKit` en isolation. Le navigateur simule des comptes connectés. Aucune écriture Steam réelle durant ce test.

## Mode éditeur Steamworks distinct

**Les bots ASF ordinaires restent en lecture seule.** Le service Player fourni avec ASF 7.0.0.12 assure la lecture. Les messages internes SteamKit ne confèrent aucun droit documenté de modifier des jeux tiers. [ISteamUserStats en jeu](https://partner.steamgames.com/doc/api/ISteamUserStats) de Valve exige le contexte du jeu. L’[API Web SetUserStatsForGame](https://partner.steamgames.com/doc/webapi/ISteamUserStats#SetUserStatsForGame) côté serveur est réservée à l’éditeur. Une clé Steam Web API personnelle ne suffit pas.

### Prérequis pour l’éditeur

Réservé au serveur sécurisé de l’éditeur. Ne communiquez jamais la clé aux joueurs et ne la saisissez ni dans ASF.json, les fichiers du plugin, un navigateur ou une discussion. Limitez les plugins et administrateurs aux tiers de confiance. Sécurisez tout ASF IPC, y compris la route propriétaire /Api/Command. À distance, imposez TLS et des restrictions d’accès. Steam POST exige les en-têtes Authentication et X-ASFAM-Request. setstat exige aussi HTTPS ou la boucle locale. IPC actif sans IPCPassword désactive l’adaptateur éditeur.

Configurez l’environnement du processus serveur puis redémarrez ASF. Sans configuration, l’adaptateur reste désactivé.

* `ASFAM_PUBLISHER_KEY_<AppID>` contient la clé éditeur autorisée pour l’application, issue du gestionnaire de secrets du serveur. Transmission à Valve via [x-webapi-key](https://partner.steamgames.com/doc/webapi_overview/auth).
* `ASFAM_PUBLISHER_POLICY` contient un tableau JSON avec une seule entrée par combinaison AppID, nom du bot et SteamID64. Achievements et Statistics listent les noms API du jeu autorisés. Aucun joker. L’autorisation locale ne remplace pas les droits Steam.
* Exemple fictif avec une seule statistique

```json
[{"App":123456,"Bot":"QA","SteamId64":"76561198000000000","Achievements":[],"Statistics":["score"]}]
```

Une liste de succès non vide exige aussi deux valeurs uint32 distinctes `UnlockValue` et `ResetValue` validées par l’éditeur pour ce jeu. Valve spécifie uint32 sans correspondance universelle pour déblocage et réinitialisation. Le plugin n’en suppose aucune. Sans validation, laissez la liste vide. Statistiques limitées aux Int32 de 0 à 2147483647. Float, taux moyens, types inconnus, dates arbitraires et remise à zéro globale exclus. Respectez les [règles du jeu et champs gérés par le serveur](https://partner.steamgames.com/doc/features/achievements).

### Commandes et interface web

Commandes Steam réservées au propriétaire ASF. Syntaxe via `!ach help steam`. Identifiants et noms donnés en exemple.

| Commande | Effet |
| --- | --- |
| `!ach support 123456` | Vérifier les droits locaux sans écriture chez Valve |
| `!ach unlock 123456 WIN FIRST` | Préparer les déblocages |
| `!ach reset 123456 WIN` | Prévisualiser la réinitialisation d’un succès |
| `!ach setstat 123456 3 14 4 25` | Préparer deux paires StatID/valeur |
| `!ach bot QA confirm <Code>` | Confirmer une fois l’aperçu de ce bot |

Sélectionnez les succès ou saisissez les statistiques sur la page courante du navigateur. Limite de 100 succès ou 50 statistiques par opération. Chaque entrée doit être admissible. Une cible déjà atteinte invalide la sélection.

Sous `/Api/EXAAchievementManager/Bots/{bot}/Games/{app}` utilisez `GET Permissions` et `POST Steam/{operation}`. unlock, reset et setstat reçoivent SteamId64 et Arguments, tableau de chaînes au format commande sans AppID. La réponse contient Message et Ticket. Pour confirm, Arguments contient uniquement ce ticket et Confirm vaut true.

Seul le dernier aperçu par bot vaut deux minutes, lié au bot, compte, canal et jeu. Avant écriture, les données actualisées sont comparées à l’aperçu puis sauvegardées avec une entrée en attente dans l’historique. Le bot relit ensuite sans cache. Confirmation tardive ou absente signalée comme erreur. Des changements partiels sont possibles. Vérifiez d’abord l’état réel. Ni nouvel essai automatique ni annulation Steam. Undo et Restore restent locaux.

Tests avec réponses simulées et adaptateur HTTP local. API éditeur réelle non testée avec clés ou comptes de production. Exécutez le test IPC sans droits éditeur actifs.

## Requête minimale et initialisation facultative à zéro

Si les deux réponses standard de Portal 2 sont identiques et vides, ClientGetUserStats suit [CatPoweredPlugins](https://github.com/CatPoweredPlugins/ASFAchievementManager/blob/main/ASFAchievementManager/AchievementHandler.cs) avec les seuls identifiants du jeu et de Steam, sans CRC ni version du schéma. Les valeurs brutes vérifiées avec CRC concordant et schéma identique priment. Le diagnostic des statistiques distingue la requête minimale.

Cette option de la section existante d’ASF.json est désactivée par défaut. Elle concerne tous les bots autorisés de l’instance. Exemple désactivé

```json
{
  "EXAAchievementManager": {
    "SteamKitApps": [620],
    "AssumeZeroForPortalWake": false
  }
}
```

L’exception Weckruf (champ 0, bit 1) exige `true`, 0/51, des réponses standard identiques et vides, une requête minimale et des contrôles CRC vides. Seul le bit 0 peut être sans correspondance. Les vérifications du schéma et des protections restent actives. **Un bit 0 activé risque d’être perdu.** Une sauvegarde ne récupère pas une valeur inconnue. Aperçu et confirmation vérifient séparément les données.

Les commandes propriétaire ASF ne nécessitent aucun proxy web. HTTP transmet mot de passe et commandes en clair. `!ach bot Demo support 620` vérifie les droits et `!ach bot Demo unlock 620 ACH.SURVIVE_CONTAINER_RIDE` prépare un aperçu. Seule une confirmation distincte envoie les données à Steam.

## Contre-vérification CRC et HTTPS derrière NGINX Proxy Manager

Après deux réponses identiques et vides de Portal 2, Statistiques répète une fois les deux lectures avec le CRC local 0xFFFFFFFF pour détecter expérimentalement une réponse en cache. Le protocole ne garantit pas une lecture complète. Le diagnostic affiche le bit 0 uniquement si les deux contrôles fournissent explicitement identifiant et valeur du champ, avec schéma identique et version vérifiée. Ces réponses restent exclues des autorisations, sauvegardes et écritures.

### Configurer HTTPS

1. Utilisez un nom DNS interne avec certificat de confiance correspondant. Limitez l’hôte proxy aux clients LAN ou VPN prévus. Gardez privés l’administration ASF et le port administrateur NPM.
2. Dirigez NPM vers ASF. Dans un réseau Docker dédié, utilisez le nom du service ASF et le port HTTP interne 1242. Isolez le serveur sur un réseau protégé. Activez Websockets, sélectionnez le certificat, activez Force SSL et conservez le mot de passe IPC.
3. Le [guide ASF IPC](https://github.com/JustArchiNET/ArchiSteamFarm/wiki/IPC) décrit Kestrel.KnownNetworks dans IPC.config. Vérifiez le réseau avant application. Ajoutez uniquement l’adresse source fixe réelle du proxy dédié en /32 ou /128. Ne faites confiance ni à une adresse NAT partagée ni à un sous-réseau Docker ou LAN entier.
4. NGINX doit définir correctement Host, X-Forwarded-For et X-Forwarded-Proto. Au point de terminaison TLS, utilisez le protocole réel de connexion sans tenir compte des indications du client. Avec une configuration NGINX personnalisée, vérifiez les directives effectives du bloc location du proxy.
5. Ouvrez les paramètres en HTTPS sous /EXAAchievementManager/. « ASF détecte HTTPS » confirme la détection serveur. Pour imposer HTTPS, bloquez HTTP direct sur le réseau ou le proxy. Protégez aussi les commandes ASF et les autres routes IPC par des règles réseau.

### Portal 2 et bit 0

Dans le schéma vérifié, les bits 1 à 31 du champ 0 correspondent aux succès. Le bit 0 reste sans correspondance, signification ni valeur indiquée. L’aperçu Weckruf distingue les deux résultats possibles. Sans valeur brute, ce masque est bloqué par défaut. Un identifiant de statistique absent ou en double bloque l’écriture. Une valeur brute explicite permet de préserver les bits voisins.

### Premier déblocage expérimental

Pour une fiche Portal 2 vide, seul Weckruf est admissible avec autorisation SteamKit. Il faut deux réponses vides avec schéma identique et CRC 0 explicite, exactement 0/51, des noms uniques et les 32 bits du bloc attribués. Seule l’exception AssumeZeroForPortalWake ci-dessus tolère le bit 0 absent. Protections, règles de progression ou valeurs initiales divergentes bloquent le déblocage. La valeur initiale est déduite. Acceptation Steam non vérifiée en direct.

1. Comme propriétaire ASF, vérifiez les conditions sans écriture avec `!ach bot Demo support 620`. Succès affiche aussi le résultat. La simulation reste distincte.
2. Utilisez `!ach bot Demo unlock 620 ACH.SURVIVE_CONTAINER_RIDE` pour un aperçu sans écriture de la session du bot. L’aperçu web exige une confirmation distincte via le même transport.
3. Pour une modification réelle uniquement, utilisez la commande de confirmation affichée dans le même canal sous deux minutes. ASF relit et vérifie le hachage du schéma. Un seul bloc est envoyé après validation et sauvegarde locale. La sauvegarde ne peut annuler automatiquement la modification Steam.
4. Sans confirmation, revérifiez l’état avant tout nouvel essai. La progression globale seule ne prouve pas le succès.

### Aperçu de Weckruf sans écriture

Portal 2 → Succès affiche « Aperçu sans écriture · Weckruf » si les deux réponses statistiques concordent et sont vides et que Steam signale explicitement zéro déblocage avec le bon total. La route de lecture IPC ajoute `Preview`. Une correspondance complète et unique des noms affiche numéro du champ, position du bit et masques. Sinon seule la progression apparaît.

La simulation ne fournit aucune valeur brute cible complète. Les bits non attribués restent inconnus. Impossible de confirmer cet aperçu. Il ne crée ni écriture ni sauvegarde.

## Aperçu local des valeurs initiales

L’aperçu en lecture seule exige deux requêtes réussies, des schémas binaires identiques octet par octet, deux CRC statistiques explicitement nuls et aucune statistique ni bloc de succès. Ces précautions du plugin ne prouvent pas une nouvelle partie.

Int32, Float et AvgRate utilisent la [valeur Steamworks des nouveaux joueurs](https://partner.steamgames.com/doc/features/achievements) ou zéro si absente. Données invalides et types inconnus restent indéterminés. Pour AvgRate, seul le nombre affiché compte. Aucune durée ou pondération reconstituée.

Tableau de bord et commande statistique indiquent la source. IPC fournit `InitialValue` et `InitialSource` (Schema ou ImplicitZero). `Value` et `Raw` restent vides sans valeurs du compte. Les valeurs initiales ne figurent ni dans les sauvegardes ni dans les écritures Steam et ne génèrent aucun champ de bits de succès.

## Diagnostic SteamKit2 et vérification des droits

Dépliez le diagnostic SteamKit2 dans Statistiques. IPC `Diagnostics` montre les réponses avant fusion, taille du schéma, CRC statistique, nombre de champs et de zéros explicites et jusqu’à 256 identifiants avec valeurs brutes hexadécimales par réponse. « Absent » indique un champ de valeur Protobuf manquant. Des données complètes évitent la seconde requête. Le diagnostic fait partie du rapport statistique en cache et contient des progressions personnelles. Gardez-le privé.

[SAM](https://github.com/gibbed/SteamAchievementManager/blob/master/SAM.Game/Manager.cs) utilise le schéma Steam local et interroge le client par nom. ASF lit les données transmises dans la session du bot. Un rapport vide ne prouve ni une progression précise ni un droit d’écriture.

Les autorisations SteamKit utilisent les valeurs complémentaires uniquement pour la même application, avec réponse réussie, schéma binaire identique, CRC statistique explicite concordant et valeurs cohérentes. Total ou valeurs par défaut seuls ne donnent aucun droit. L’interface distingue configuration absente et transport non sécurisé. L’installation seule n’autorise aucune écriture.

### Réponses statistiques incomplètes

Les identifiants manquants déclenchent ClientGetUserStats même si la première réponse contient des champs de bits de succès ou des nombres. Les lacunes sont comblées par identifiant. Les zéros explicites sont conservés.

Les 118 champs du schéma Portal 2 décrivent les statistiques possibles. Leur nombre fourni par Steam varie selon le compte. Tableau de bord et commande indiquent « Aucune valeur du compte » et la [valeur initiale Steamworks](https://partner.steamgames.com/doc/features/achievements) si connue. Ces champs restent en lecture seule et ne sont pas sauvegardés comme valeurs du compte.

### Images des jeux et données utilisateur absentes

Dans la bibliothèque et les applications récentes, le navigateur charge la bannière Steam par AppID, puis essaie le second CDN Steam, l’icône du jeu si son empreinte existe, enfin les initiales ou l’AppID. Les requêtes vers shared.akamai.steamstatic.com et cdn.cloudflare.steamstatic.com omettent référent et mot de passe IPC. Le blocage des CDN peut modifier l’affichage.

La lecture ne nécessite pas SteamKitApps. Les définitions GetGameAchievements sont d’abord associées à GetUserAchievements. En cas de lacunes, le schéma relie les noms API des succès aux bits statistiques. Si GetUserStats omet valeurs brutes ou schéma, SteamKit2 ClientGetUserStats complète la lecture. Seules les réponses correspondantes de la même session et application sont utilisées.

GetAchievementsProgress peut compléter les états si le total correspond exactement et le résultat est sans ambiguïté, par exemple 0 déblocage confirmé pour 51 définitions et 51 succès signalés. Les états ambigus restent inconnus. L’interface signale les états déduits. La progression seule ne donne ni dates ni confirmation d’écriture.

La page Statistiques vide distingue schémas de succès seuls, champs sans valeurs du joueur et données absentes. Aucune valeur inventée. Après installation de la DLL et de www, redémarrez ASF et rechargez la page. Avec un bot connecté, ouvrez les AppID 620 et 108710 et vérifiez les sources des états et avis statistiques. Tests de version avec comptes fictifs et vrais CDN Steam pour les images.

## Temps restant et reconnexion

Pendant l’attente, le plugin enregistre le temps restant dans le planning toutes les 30 secondes. Une pause normale enregistre le solde actuel. Une interruption brutale conserve la dernière sauvegarde réussie. Le temps hors ligne est exclu. Même un solde inférieur à deux minutes est conservé. Les anciens plannings restent lisibles sans points de reprise périodiques antérieurs. Une erreur de sauvegarde suspend la tâche. ASF ou le planificateur connecte le bot.

Après erreur de lecture temporaire, nouvelles tentatives après 5, 10 et 20 secondes. Un marqueur persistant précède l’envoi. Écriture incertaine ou interruption après marquage déclenche une vérification Steam. Si le succès reste verrouillé ou incertain, la tâche s’arrête sans renvoi automatique. Les cibles débloquées ailleurs sont ignorées à la prochaine synchronisation. De nouvelles cibles verrouillées hors confirmation exigent un nouveau planning.

Le tableau de bord vérifie IPC toutes les 15 secondes. En panne, le délai passe de 2 à 30 secondes maximum. Aucune modification répétée automatiquement. Une session expirée exige le mot de passe IPC. Une différence de version du plugin affiche un bouton de rechargement. Rechargez entièrement après migration d’une ancienne interface.

L’historique actif est scindé au-delà de 2 000 entrées ou dès 4 MiB avec plus de 100 entrées. Les anciennes figurent dans history-*.json du dossier de compte NAS. Tableau de bord, export et nouvelles sauvegardes utilisent l’historique actif. Sauvegardez séparément les archives, jamais supprimées automatiquement. Les suppressions en attente sont retentées au prochain enregistrement. Le tableau indique leur nombre et les anciennes sauvegardes au-delà de 20.

## Recherche, langue et apparence

Jeux actualise les résultats 180 millisecondes après la dernière saisie. Entrée et Rechercher restent disponibles. L’en-tête utilise l’image Steam du jeu sélectionné avec le même remplacement que la bibliothèque.

Les paramètres proposent allemand, anglais, russe et français et 14 palettes avec aperçu. Le navigateur mémorise les choix par adresse du tableau de bord. Format de date et fuseau horaire restent indépendants. Contenu Steam et messages serveur gardent leur langue d’origine.

Lors de la mise à jour, copiez tout www avec languages.js et themes.css et rechargez entièrement les onglets ouverts du tableau de bord.

## File d’attente

Sur le tableau de bord et dans Succès, dépliez la file des étapes en attente de la tâche confirmée dans l’ordre. La première ligne souligne le prochain succès. Les dates au plus tôt reculent si les confirmations tardent. En pause, chaque ligne indique le délai depuis la reprise. Actualisation toutes les 15 secondes depuis le seul planning local. Les étapes confirmées disparaissent, le compteur reste visible.

### Reprise automatique

Les plannings confirmés sont enregistrés par bot sous `config/EXAAchievementManager/automatic/`. Montez ce répertoire durablement dans le conteneur et protégez-le des écritures non autorisées. Replanifiez et confirmez une fois les tâches 0.19.0.

Un arrêt par le planificateur ou une déconnexion suspend la tâche. Après reconnexion du même bot avec le même SteamID seulement, le plugin vérifie états et droits et ignore les succès déjà obtenus. Champs de bits absents, états inconnus ou nouveaux succès verrouillés hors planning restant arrêtent le traitement. Le planificateur démarre le bot.

Le temps hors ligne ne réduit pas le solde enregistré. Aucun rattrapage en série. Tableau de bord et Succès affichent motif de pause, progression et prochaine échéance. « Arrêter l’automatisation » termine définitivement la tâche même hors ligne. Après erreur de sauvegarde, vérifiez l’état enregistré avant redémarrage.

### Planning automatique

Succès → Legit Game Unlock → Vérifier le planning automatique affiche tous les succès verrouillés avec dates au plus tôt. Laissez vide pour Portal 2 ou indiquez deux à cinq SteamID64 publics tiers avec horodatages complets. La sélection manuelle ne limite pas le planning. L’aperçu expire après cinq minutes. Seul « Démarrer l’automatisation » autorise toutes les modifications listées. La tâche continue navigateur fermé. Succès affiche l’état et « Arrêter l’automatisation ». Une étape déjà envoyée peut aboutir.

L’ordre suit les rangs comparés. Pour chaque succès de chaque profil, l’écart depuis l’horodatage précédent est borné entre 2 et 45 minutes. Premier rang à 2 minutes. La médiane des écarts bornés est retenue. Une heure est ajoutée avant de dépasser deux heures cumulées. Ces estimations incluent des pauses possibles sans mesurer le temps joué. Les succès obtenus sont ignorés. L’attente commence après confirmation précédente. Aucun jeu lancé ni horodatage modifié.

SteamKit uniquement avec champs de bits présents et droits complets. Une tâche active ou suspendue maximum par bot. Après échec de vérification ou d’écriture, consultez Steam et l’historique avant de replanifier. Chaque étape utilise aperçu, sauvegarde et vérification Steam existants. HTTP uniquement sur réseaux de confiance.

IPC utilise POST Bots/{bot}/Games/{app}/Automatic/{actionName} avec Authentication, X-ASFAM-Request 1 et LocalOperation. preview reçoit les identifiants de profils dans Arguments. start exige le ticket unique dans Arguments et Confirm=true. status et stop prennent Arguments vide. Pour modifier la file, indiquez l’AppID de la tâche courante dans le chemin.

| Action | Arguments | Confirm |
| --- | --- | --- |
| preview | Liste des profils de comparaison | false |
| start | Ticket unique de l’aperçu | true |
| status, pause, stop | Liste vide | false |
| resume, stopQueue | Liste vide | true |
| earlier, later, remove | AppID du jeu en attente sous forme de chaîne | true |

`stopQueue` arrête aussi les jeux en attente. Pour consulter uniquement l’état de l’application 620, envoyez à `/Api/EXAAchievementManager/Bots/{bot}/Games/620/Automatic/status` en remplaçant l’identifiant du compte par la chaîne de `Bots`.

```json
{"SteamId64":"<SteamID64>","Arguments":[],"Confirm":false}
```

Le contrôleur de planning accepte 2048 octets par requête maximum. Rechargez les bots après changement de compte. `Notices` dans la réponse du bot fournit les notifications avec `Id`, `Utc`, `App`, `Kind` et éventuellement `Detail`. Ce champ peut manquer dans les anciens plannings.

## Portal 2 et Legit Game Unlock

Dans la section `EXAAchievementManager` existante d’ASF.json, ajoutez au besoin `"AssumeZeroForPortalMissingBlocks": true`. Par défaut false. Incluez l’application 620 dans SteamKitApps. Après redémarrage, le bloc manquant exige des données brutes concordantes du champ 0, une attribution correcte de 31 et 20 entrées, des cibles non protégées et une progression concordante. AssumeZeroForPortalWake reste indépendant.

Aucun zéro écrit au démarrage. L’aperçu simple ou multiple indique les masques cibles. Seul un déblocage confirmé transmet les champs concernés. Zéro est supposé pour les champs absents. Des bits inconnus peuvent être perdus sans récupération possible par sauvegarde. Les valeurs réelles rétablissent les contrôles normaux. La vérification stricte Steam n’écrase plus le cache d’affichage.

Ouvrez Legit Game Unlock dans Succès. Laissez vide pour les comparaisons Portal 2 intégrées. Pour tout jeu, vous pouvez indiquer deux à cinq SteamID64 publics tiers. La route IPC de lecture `POST Bots/{bot}/Games/{app}/Order` attend un tableau JSON de chaînes et X-ASFAM-Request 1. Elle récupère les profils via SteamKit2. Horodatages complets et identifiants concordants requis. Profils cachés, listes incomplètes ou horodatages tous identiques ne donnent aucune recommandation.

Tri par rang moyen, puis rang maximal et identifiant API. Les déblocages simultanés partagent un rang. La recommandation ne garantit pas les prérequis narratifs ou coopératifs. Le prochain succès verrouillé a son propre aperçu. États inconnus ou droits manquants arrêtent le traitement. Réaffichez l’ordre après confirmation. L’action individuelle reste disponible. Impossible d’antidater.

Deux profils publics Portal 2 ont été identifiés via [completionist.me](https://completionist.me/steam/app/620). Données fournies avec rangs, identifiants de succès et intervalles anonymisés.

## Sélection de succès via HTTP

Dans Succès, sélectionnez jusqu’à 100 entrées admissibles de même état, choisissez « Débloquer la sélection » ou « Réinitialiser la sélection » puis vérifiez l’aperçu. Seul « Modifier maintenant » confirme. Aperçu valable deux minutes. Droits par jeu et contrôles des données brutes Steam restent applicables.

HTTP est disponible par défaut pour ces actions sur toutes les adresses ASF IPC accessibles. Le plugin n’ajoute aucun filtrage réseau. Mot de passe IPC et commandes peuvent être interceptés et modifiés. Limitez l’accès aux appareils de confiance et n’exposez jamais HTTP publiquement. HTTPS reste pris en charge.
