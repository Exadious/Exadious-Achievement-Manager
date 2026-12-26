<div align="center">
  <img src="docs/brand/exadious-shield.png" width="136" alt="Exadious">
  <h1>Exadious Achievement Manager</h1>
  <hr width="85%">
  <p>Gérez les succès et les statistiques Steam de vos bots ArchiSteamFarm.</p>
  <p>
    <img alt="v1.1.0" src="https://img.shields.io/badge/v-1.1.0-E8212B?style=for-the-badge&amp;labelColor=1B191A">
    <img alt="ASF 7.0.0.12" src="https://img.shields.io/badge/ASF-7.0.0.12-242122?style=for-the-badge&amp;labelColor=B81721">
    <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-E8212B?style=for-the-badge&amp;labelColor=1B191A">
  </p>
  <p><strong><a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.1.0/Exadious-Achievement-Manager-1.1.0.zip">1.1.0 · Télécharger le plugin (.zip)</a></strong> · <a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.1.0">Notes de version</a></p>
  <p><a href="docs/Manual.fr.md">Guide</a> · <a href="CHANGELOG.fr.md">Historique des versions</a> · <a href="ROADMAP.md">Feuille de route</a></p>
  <p><a href="README.md">English</a> · <a href="README.de.md">Deutsch</a> · <a href="README.ru.md">Русский</a> · <strong>Français</strong></p>
</div>

<p align="center">
  <img src="docs/dashboard-fr.png" width="960" alt="Tableau de bord avec données fictives, répartition des jeux et activité sur sept jours">
</p>

## À propos du projet

Exadious Achievement Manager réunit les bibliothèques Steam de vos bots ArchiSteamFarm dans un seul tableau de bord web. Passez d’un bot à l’autre pour voir, par exemple, quels succès de Portal 2 restent à débloquer sur chaque compte. Une fois le planning automatique confirmé, ASF continue de traiter la file d’attente même si vous fermez le navigateur.

## Fonctionnalités

<p align="left">
  <img width="367" src="docs/features/fr/library.svg" alt="Bibliothèque — Recherchez en direct et ajoutez des jeux aux favoris." title="Bibliothèque — Recherchez des jeux à mesure que vous tapez, passez des vignettes à la liste et ajoutez des favoris.">&nbsp;&nbsp; <img width="367" src="docs/features/fr/achievements.svg" alt="Succès — Filtrez par rareté et prévisualisez les modifications." title="Succès — Filtrez par rareté, enregistrez vos sélections dans des profils et vérifiez les changements avant de débloquer ou de réinitialiser des succès.">
</p>

<p align="left">
  <img width="367" src="docs/features/fr/statistics.svg" alt="Statistiques — Comparez votre progression sur 7 ou 30 jours." title="Statistiques — Suivez les valeurs, modifiez les champs pris en charge et comparez votre progression sur 7 ou 30 jours.">&nbsp;&nbsp; <img width="367" src="docs/features/fr/automation.svg" alt="Automatisation — La file de jeux reprend après un redémarrage d’ASF." title="Automatisation — Ajoutez plusieurs jeux à la file, mettez-la en pause et reprenez automatiquement après un redémarrage d’ASF.">
</p>

<p align="left">
  <img width="367" src="docs/features/fr/history.svg" alt="Historique — Comparez les sauvegardes et exportez l’historique en JSON." title="Historique — Consultez les notifications, comparez jusqu’à 20 sauvegardes par bot et par compte et exportez l’historique en JSON.">&nbsp;&nbsp; <img width="367" src="docs/features/fr/appearance.svg" alt="Affichage — Choisissez parmi 14 thèmes et quatre langues." title="Affichage — Choisissez parmi 14 thèmes et quatre langues et définissez votre page d’accueil.">
</p>

## Démarrage rapide

Conçu pour ArchiSteamFarm 7.0.0.12 (.NET 11). Le tableau de bord utilise ASF IPC.

> [Migration vers EXAAchievementManager](docs/Manual.fr.md#migration-vers-exaachievementmanager)

1. Arrêtez ASF et sauvegardez le plugin et le dossier config. [Compiler la version 1.1.0](docs/Manual.fr.md#compilation-avec-powershell).
2. Retirez l’ancien plugin du chemin de recherche. Ne chargez jamais les deux DLL. Extrayez le nouveau ZIP pour obtenir ces chemins — `plugins/EXAAchievementManager/EXAAchievementManager.dll`, `plugins/EXAAchievementManager/www/index.html`.
3. Démarrez ASF avec IPC activé. Ouvrez le **tableau de bord** (`/EXAAchievementManager/`) et sélectionnez un bot en ligne.

## Vérifier un premier jeu

Dans **Jeux**, recherchez Portal 2 par nom ou par AppID `620`, puis ouvrez **Succès**. Pour consulter la même liste dans ASF, remplacez `Demo` par le nom de votre bot.

```text
!ach bot Demo list 620
```

Par défaut, le plugin accède à Steam en lecture seule. Si une valeur manque, consultez le diagnostic SteamKit2 dans **Statistiques**. Une valeur inconnue peut différer de zéro.

> [!IMPORTANT]
> Les modifications via SteamKit sont expérimentales et nécessitent une autorisation par jeu. HTTP transmet le mot de passe IPC en clair. Limitez l’accès aux appareils de confiance. La modification des statistiques dans le navigateur exige HTTPS ou une connexion en boucle locale.

---

## Contributeurs

Exadious

<div align="center">

EXADIOUS

BUILDING TOOLS. CREATING EXPERIENCES.

Made with passion by Exadious.

</div>
