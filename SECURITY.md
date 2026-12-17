# Politique de sécurité

## Signaler une vulnérabilité

Ne publiez **pas** de faille de sécurité dans une issue, une pull request ou une discussion publique.

Utilisez le signalement privé de GitHub : onglet **Security** du dépôt, puis **Report a vulnerability**
(https://github.com/webbist/Webbist.AideEnLigne/security/advisories/new).

Indiquez, si possible :
- le composant touché (`UI.Blazor`, `API`, `Services`, `Model` ou `Data`) ;
- les étapes pour reproduire le problème ;
- l'impact que vous estimez ;
- la version ou le commit concerné.

Ne joignez aucune donnée personnelle réelle ni aucun secret réel : utilisez des valeurs fictives.

## Versions prises en charge

Seule la branche `main` est maintenue. Les correctifs de sécurité y sont appliqués ; il n'y a pas de versions antérieures supportées.

## Ce que vous pouvez attendre

Les signalements sont traités au mieux, par une seule personne. Un accusé de réception est visé
dans un délai raisonnable, puis une correction ou une réponse motivée. Merci de laisser un délai
avant toute divulgation publique, le temps de publier un correctif.

## Portée

Ce dépôt contient l'application Aide en ligne (Webbist.AideEnLigne). Les produits hôtes
(fournisseur d'identité, API d'éligibilité) et leurs services sont hors de ce dépôt : un
problème qui les concerne doit être signalé à leurs responsables respectifs.

Les secrets et la configuration réelle ne font pas partie du dépôt (voir `README.md`). Si vous en
trouvez un, signalez-le de la même façon.

## Licence

Ce projet est distribué sous GNU General Public License, version 2 (voir `LICENSE` et `NOTICE`).
