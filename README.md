# Webbist.AideEnLigne

**Aide en ligne** (AEL) est un espace de questions-réponses destiné aux clubs sportifs : les membres posent
des questions, les clubs et les administrateurs y répondent. Il est offert aux produits hôtes d'un
écosystème de plateformes sportives, sous la forme d'une plateforme à part entière.

## Origine du projet

Webbist.AideEnLigne est un **fork** d'[AssistClub](https://github.com/cegepst/AssistClub), un projet publié sous
licence GPL v2. Le projet a **divergé** pour être déployé dans l'écosystème des
plateformes sportives :

- authentification unique (SSO) avec OpenID Connect au lieu de Google ;
- accès réservé aux **propriétaires et responsables de clubs** reconnus par le produit hôte ;
- une instance, une base de données et une configuration par plateforme, avec un seul code ;
- plus de nom de sport, de club ou de domaine en dur dans le code ;
- plus de Docker ; renommage complet en `Webbist.AideEnLigne`.

Aucune contribution n'est prévue vers le dépôt d'origine. La licence GPL v2 s'applique toujours (voir `LICENSE`).

## Architecture

| Projet | Rôle |
|---|---|
| `Webbist.AideEnLigne.UI.Blazor` | Interface Blazor Server, connexion OpenID Connect, appels à l'API et au produit hôte |
| `Webbist.AideEnLigne.API` | API REST (utilisateurs, questions, réponses, catégories, fichiers, notifications) |
| `Webbist.AideEnLigne.Services` | Logique applicative et envoi des courriels |
| `Webbist.AideEnLigne.Model` | Dépôts (accès aux données) |
| `Webbist.AideEnLigne.Data` | Entités, `DbContext` et script SQL (`sql/database.sql`) |
| `Webbist.AideEnLigne.Tests` | Tests MSTest |

### Connexion et accès

1. « Se connecter » redirige vers le fournisseur d'identité OpenID Connect (flux code + PKCE). Si l'utilisateur n'a
   pas de session, le fournisseur le renvoie vers la page de connexion du produit hôte.
2. Au retour, AEL interroge l'**API d'éligibilité** du produit (`ProductApi`) avec l'identifiant `sub` de l'utilisateur.
   Seuls les propriétaires et responsables de club sont acceptés ; toute erreur ou réponse inattendue refuse l'accès.
3. Le profil AEL est créé ou mis à jour (nom, courriel, photo, club, microsite) à chaque connexion.
   L'identifiant du profil est le `sub` : il est le même dans tous les produits.

### Rôles

- Tout nouveau profil reçoit le rôle **`user`**. Ni le client ni l'API ne peuvent en choisir un autre.
- Le rôle `admin` n'est donné que **directement dans la base de données** ; aucune API ni interface ne le permet :

  ```sql
  UPDATE Users SET Role = 'admin' WHERE Id = '<sub de l''utilisateur>';
  ```

  Le nouveau rôle est pris en compte à la connexion suivante. Un administrateur a aussi le rôle `user`.
- Les mises à jour de profil ne modifient jamais le rôle.

## Prérequis

- [SDK .NET 10](https://dotnet.microsoft.com/download)
- SQL Server (instance locale, LocalDB ou serveur distant)
- Un client OpenID Connect enregistré chez le fournisseur d'identité, et l'API d'éligibilité du produit hôte

## Base de données

Exécutez `Webbist.AideEnLigne.Data/sql/database.sql` sur votre instance SQL Server. Le script crée la base
(`wmael` par défaut ; adaptez le nom au besoin, une base par plateforme) et les tables. Il n'y a pas de migration
Entity Framework.

## Configuration

Les valeurs sensibles ne sont **jamais** versionnées. En développement, utilisez `dotnet user-secrets` (interface) ou
des variables d'environnement. Ailleurs (IIS, Azure App Service), utilisez des variables d'environnement, où `:` se
remplace par `__` (par exemple `IdentityProvider__ClientSecret`).

### Interface (`Webbist.AideEnLigne.UI.Blazor`)

| Clé | Description |
|---|---|
| `Platform:Key`, `Platform:Name` | Identifiant technique et nom affiché de la plateforme |
| `Platform:BaseUrl` | URL publique d'AEL (HTTPS) ; le retour de connexion est `{BaseUrl}/auth/callback` |
| `Platform:MainSiteUrl` | Page d'accueil du produit hôte (lien de la page « accès refusé ») |
| `Platform:AccentColor`, `Platform:HeaderColor` | Couleurs `#RRGGBB` du produit hôte (`DesignDefaultAccentColor`, `DesignDefaultHeaderColor`) ; défaut `#466594` / `#5c935a` |
| `Platform:EmailFrom`, `Platform:EmailLogoUrl` | Expéditeur et logo des courriels (facultatif) |
| `IdentityProvider:Authority`, `ClientId`, `ClientSecret` | Fournisseur d'identité et client OIDC |
| `ProductApi:EligibilityApiUrl`, `EligibilityApiKey` | API d'éligibilité du produit hôte et sa clé (`X-Api-Key`) |
| `Api:BaseUrl` | URL de l'API REST d'AEL |

Hors développement, toutes les URL doivent être en HTTPS ; l'application refuse de démarrer sinon. En développement,
HTTP est toléré. Les cookies d'AEL sont de type `__Host-` (Secure) : servez l'interface en **HTTPS**
(profil `https` de Visual Studio ou IIS). L'URL de retour de connexion doit être enregistrée pour le client OIDC.

### API (`Webbist.AideEnLigne.API`)

| Clé | Description |
|---|---|
| `ConnectionStrings:DefaultConnection` | Chaîne de connexion SQL Server |
| `EmailSettings:*` | SMTP (`Host`, `Port`, `Username`, `Password`) ou SendGrid (`ApiKey`) |
| `Platform:Name`, `BaseUrl`, `EmailFrom`, `EmailLogoUrl` | Identité de la plateforme dans les courriels de notification |

L'API écoute sur `http://*:5284`.

> **L'API n'a pas d'authentification.** Ne l'exposez pas publiquement : elle ne doit être joignable que par
> l'interface (réseau privé, restriction d'accès à l'App Service).

## Lancer en local

```bash
dotnet build
dotnet run --project Webbist.AideEnLigne.API
dotnet run --project Webbist.AideEnLigne.UI.Blazor --launch-profile https
```

Les deux projets doivent être configurés (voir ci-dessus) avant le premier démarrage.

## Tests

```bash
dotnet test
```

## Licence

GNU General Public License, version 2 (voir `LICENSE`). Projet dérivé d'AssistClub
(premier commit le 2025-03-02) ; les modifications
de Webbist datent du 2025-06-10 (voir l'historique Git et `NOTICE`).

**Marque :** Webbist est une marque de commerce enregistrée. La GPL ne donne aucun droit sur cette
marque ni sur ses logos (voir `NOTICE`).

**Exception :** le logo, les icônes et les images de marque de Webbist sont © Webbist,
tous droits réservés, et ne sont pas couverts par la GPL (voir `NOTICE`). Les fichiers
`wwwroot/images/logo.png`, `wwwroot/images/photoDefault.jpg` et `wwwroot/favicon.*` du dépôt
sont des images génériques de remplacement.

## Déploiement IIS

```powershell
.\deploy\Deploy-IIS.ps1
```

Le script publie en Release, copie vers le site IIS (`-Destination`, par défaut
`C:\inetpub\webbist-ael`) sans écraser `appsettings*.json`, `web.config` ni `logs`, puis vérifie
`-HealthUrl`. Les vraies images de marque sont conservées dans `.branding\` à la racine du dépôt,
**ignoré par Git** (ou dans `-BrandingPath`), avec la même arborescence que `wwwroot`
(`images\logo.png`, `images\photoDefault.jpg`, `favicon.ico`, `favicon.png`); elles remplacent
les images génériques lors du déploiement. Si ce dossier n'existe pas, les images génériques
sont déployées.
