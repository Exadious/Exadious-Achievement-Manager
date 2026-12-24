# Historique des versions · Exadious Achievement Manager

[English](CHANGELOG.md) · [Deutsch](CHANGELOG.de.md) · [Русский](CHANGELOG.ru.md) · **Français**

[README](README.fr.md) · [Guide](docs/Manual.fr.md) · [GitHub Releases](https://github.com/Exadious/Exadious-Achievement-Manager/releases)

Certaines versions de développement n’ont pas de publication GitHub distincte.

## [1.1.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.1.0)

[Migration vers EXAAchievementManager](docs/Manual.fr.md#migration-vers-exaachievementmanager)

`ASFAchievementManager` → `EXAAchievementManager`

Arrêtez ASF et sauvegardez le plugin et tout le dossier config. Retirez l’ancien plugin du chemin de recherche. Renommez le dossier de données sous config et la clé ASF.json avec le nouvel identifiant. Les anciens noms restent acceptés séparément. La présence des deux dossiers ou des deux clés désactive le plugin. Actualisez les favoris et clients IPC. Avant tout retour en arrière, rétablissez les anciens noms.

## [1.0.0](https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.0.0)

- Le nouveau nom apparaît dans ASF, IPC, le navigateur et le tableau de bord. La DLL, la clé de configuration, le dossier de données et les adresses restent identiques.
- Si le stockage est bloqué, les préférences restent utilisables dans l’onglet. Les formats de date et tailles de page invalides reprennent leurs valeurs par défaut.
- Ajout de messages sur les redémarrages, déconnexions et erreurs de stockage dans quatre langues. Un test vérifie 391 entrées.
- Documentation de l’installation, des mises à jour, du retour à une version antérieure et du dépannage.

## 0.32.0

Choix de la page d’accueil, de la vue, de la période et de l’heure par navigateur. Espacement compact, animations réduites et paysage de montagne facultatif.

## 0.31.0

La cloche affiche les 50 derniers événements automatiques avec filtre de priorité et statut de lecture local.

## 0.30.0

Ajout, déplacement et retrait de jeux par bot. Le plan suivant démarre à la fin du précédent.

## 0.29.0

Vérification des sauvegardes, filtres, liens vers l’historique et téléchargements JSON.

## 0.28.0

Statistiques de bibliothèque, anneau de progression et graphiques sur 7 ou 30 jours.

## 0.27.0

Détails des succès, taux mondiaux et filtres par rareté, visibilité et DLC.

## 0.26.0

Vignettes adaptatives et vue en liste mémorisée. La file conserve sa position de défilement entre les étapes.

## 0.25.0

Nouvelle page d’automatisation avec compte à rebours, pause manuelle et confirmation de reprise.

## 0.24.0

Sauvegarde du temps restant toutes les 30 secondes, reconnexion du tableau de bord et limitation des tentatives de lecture.

## 0.23.0

Suppression manuelle et conservation de 20 sauvegardes par bot et par compte.

## 0.22.0

Recherche instantanée, illustrations dans l’en-tête, quatre langues et 14 thèmes.

## 0.21.0

Affichage des succès en attente, délais et premières heures possibles de déblocage.

## 0.20.0

Reprise des plans après une pause du planificateur ou un redémarrage d’ASF, après vérification Steam.

## 0.19.0

Plans automatiques avec aperçu et intervalles calculés à partir de profils de référence.

## 0.18.0

Legit Game Unlock classe les succès selon les profils de référence. Initialisation facultative d’autres champs de bits manquants de Portal 2.

## 0.17.1

Modification des succès sélectionnés par HTTP après aperçu et confirmation. HTTP transmet les identifiants en clair.

## 0.16.0

Requête de statistiques alternative et initialisation à zéro configurable pour Portal 2.

## 0.15.0

Contre-vérification du CRC et détection de HTTPS derrière un proxy inverse.

## 0.14.0

Adaptation des contrôles du bit 0 non attribué dans le schéma de Portal 2.

## 0.13.0

Premier déblocage expérimental de Wake Up Call via la session du bot ASF.

## 0.12.0

Aperçu de Wake Up Call sans écriture.

## 0.11.0

Aperçu local des valeurs initiales lorsque les statistiques sont vides.

## 0.10.0

Diagnostic SteamKit2 et vérification des droits d’écriture.

## 0.9.0

Requête complémentaire en cas de statistiques incomplètes.

## 0.8.0

Illustrations des jeux et indications plus précises sur les données manquantes.

## 0.2.0

Commandes de consultation de la bibliothèque, de recherche, des succès et des statistiques.
