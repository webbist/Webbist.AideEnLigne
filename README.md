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
| `Webbist.AideEnLigne.Data` | Entités, `DbContext` et scripts SQL (`SqlServer/`) |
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

### Droits sur les questions et les réponses

| Action | Qui |
|---|---|
| Poser une question, répondre, voter | Tout utilisateur connecté (l'auteur est toujours l'appelant) |
| Modifier une question ou une réponse | **L'auteur seulement** |
| Supprimer une question ou une réponse | L'auteur ou un administrateur |
| Marquer une réponse « officielle » | Un administrateur |

L'API applique ces règles : l'interface lui transmet l'identifiant de l'utilisateur connecté (`X-User-Id`, valable
parce que l'appel porte la clé d'API) et le rôle est relu dans la base, jamais dans la requête. Un refus donne 403.

## Prérequis

- [SDK .NET 10](https://dotnet.microsoft.com/download)
- SQL Server (instance locale, LocalDB ou serveur distant)
- Un client OpenID Connect enregistré chez le fournisseur d'identité, et l'API d'éligibilité du produit hôte

## Base de données

Une base par plateforme (`wmael_tel`, `wmael_pel`, `wmael_ppel`). Les scripts de `Webbist.AideEnLigne.Data/SqlServer/`
sont numérotés dans l'ordre d'exécution, chacun dans la base indiquée en en-tête :

| Étape | Script | Connecté à |
|---|---|---|
| 1 | `01-create-database.<plateforme>.sql` | `master` |
| 2 | `02-schema.sql` (commun à toutes les plateformes) | la base de la plateforme |
| 3 | `03-create-user.<plateforme>.sql` (compte `wmael_<plateforme>_app`, facultatif en local) | la base de la plateforme |

En local, laissez `@Pool` vide à l'étape 1. Les scripts ne suppriment rien (pour repartir à zéro, supprimez la base
vous-même). Pour une nouvelle plateforme, copiez les scripts `01` et `03` d'une plateforme existante et changez le nom.
Il n'y a pas de migration Entity Framework.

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
| `Api:Key` | Clé partagée avec l'API (32 caractères minimum, identique des deux côtés) |

Hors développement, toutes les URL doivent être en HTTPS ; l'application refuse de démarrer sinon. En développement,
HTTP est toléré. Les cookies d'AEL sont de type `__Host-` (Secure) : servez l'interface en **HTTPS**
(profil `https` de Visual Studio ou IIS). L'URL de retour de connexion doit être enregistrée pour le client OIDC.

### API (`Webbist.AideEnLigne.API`)

| Clé | Description |
|---|---|
| `ConnectionStrings:DefaultConnection` | Chaîne de connexion SQL Server |
| `EmailSettings:*` | SMTP (`Host`, `Port`, `Username`, `Password`) ou SendGrid (`ApiKey`) |
| `Platform:Name`, `BaseUrl`, `EmailFrom`, `EmailLogoUrl` | Identité de la plateforme dans les courriels de notification |
| `Api:Key` | Clé partagée avec l'interface (32 caractères minimum). Sans elle, l'API refuse de démarrer |

L'API écoute sur `http://*:5284`.

> **L'API n'est pas faite pour les navigateurs.** Chaque requête doit porter la clé `Api:Key` dans l'en-tête `X-Api-Key`
> (sinon : 401) ; seule l'interface l'appelle, de serveur à serveur, et il n'y a donc pas de CORS. Les pièces jointes
> sont servies aux utilisateurs connectés par l'interface (`/files/{nom}`), qui les relaie depuis l'API. Générez la clé
> avec, par exemple, `[Convert]::ToBase64String((1..48 | % { Get-Random -Max 256 }))` et rangez-la dans les secrets.
> Restreindre l'accès réseau à l'API reste une bonne défense en profondeur.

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

## Déploiement Azure (App Service)

Deux App Service (Windows, .NET 10) par plateforme : l'**interface** (publique, `ael.<domaine du produit>`) et l'**API**
(privée). Exemple pour Tennis en Ligne : `ael.tennisenligne.ca`, base `wmael_tel`.

**Avant de commencer** (sinon la connexion ne peut pas aboutir) : l'IdP (`login.webbist.com`) est déployé avec
`Clients:aide-en-ligne-tel` (`RedirectUri` = `https://ael.tennisenligne.ca/auth/callback`, `Secret`) ; TEL expose
`ClubEligibilityService.svc` et `PlayerPhotoService.svc` en production avec sa clé d'API ; la chaîne `wmu` de l'IdP est en place.

1. **Base** : exécuter les scripts `SqlServer/01-create-database.tel.sql`, `02-schema.sql` puis `03-create-user.tel.sql`
   (voir la section Base de données) après avoir renseigné le mot de passe de `wmael_tel_app` (à ranger dans Key Vault,
   secret `sql-wmael-tel`).
2. **API privée** : l'API exige la clé `Api__Key` ; en plus, mettre l'interface en intégration de réseau virtuel (sous-réseau avec
   point de terminaison de service `Microsoft.Web`), puis, sur l'App Service de l'API, n'autoriser que ce sous-réseau
   (restrictions d'accès, règle par défaut « Deny »). `Api:BaseUrl` de l'interface = URL `https://….azurewebsites.net` de l'API.
3. **Paramètres d'application** (secrets en références Key Vault `@Microsoft.KeyVault(SecretUri=…)`, identité managée avec
   le rôle *Key Vault Secrets User*) :

   | App Service | Paramètre | Valeur |
   |---|---|---|
   | Interface | `Platform__Key`, `Platform__Name`, `Platform__BaseUrl`, `Platform__MainSiteUrl` | `tel`, nom affiché, `https://ael.tennisenligne.ca`, site du produit |
   | Interface | `Platform__AccentColor`, `Platform__HeaderColor`, `Platform__EmailFrom`, `Platform__EmailLogoUrl` | thème et courriels du produit |
   | Interface | `IdentityProvider__Authority`, `IdentityProvider__ClientId` | `https://login.webbist.com`, `aide-en-ligne-tel` |
   | Interface | `IdentityProvider__ClientSecret` | **Key Vault** (le même que `Clients:aide-en-ligne-tel:Secret` de l'IdP) |
   | Interface | `ProductApi__EligibilityApiUrl` | `https://api.tennisenligne.ca/AideEnLigne/ClubEligibilityService.svc` |
   | Interface | `ProductApi__EligibilityApiKey` | **Key Vault** (`ApiKey:AideEnLigne` de TEL) |
   | Interface | `Api__BaseUrl` | URL privée de l'API |
   | Interface, API | `Api__Key` | **Key Vault** (même valeur des deux côtés, 32 caractères minimum) |
   | Interface | `AllowedHosts` | `ael.tennisenligne.ca` |
   | API | `ConnectionStrings__DefaultConnection` | **Key Vault** (compte `wmael_tel_app`) |
   | API | `EmailSettings__*`, `Platform__*` | SMTP ou SendGrid (`ApiKey` en Key Vault), identité du produit |

4. **Publication** : Visual Studio → Publier (Azure App Service) pour chacun des deux projets. Pour l'API, ne pas activer
   « Supprimer les fichiers supplémentaires » ni *Run From Package* : les pièces jointes sont écrites dans `uploads\`
   à côté de l'application (et à sauvegarder).
5. **Domaine** : domaine personnalisé `ael.tennisenligne.ca` sur l'interface, TXT `asuid` et certificat géré par App Service.
   Dans Cloudflare : CNAME proxifié vers `….azurewebsites.net`, SSL *Full (strict)*, HSTS, contournement du cache pour
   `/auth/callback`. Restreindre l'accès de l'interface aux plages Cloudflare (S-55).
6. **IP sortantes** : relever les IP sortantes de l'interface (*Networking → Outbound addresses*, ou une NAT Gateway si l'on veut une IP fixe)
   et les ajouter en règle « Allow » avant le blocage géographique de la zone `webbist.com` (IdP) et dans la règle de
   la zone `tennisenligne.ca` qui protège `ClubEligibilityService.svc` (S-53, S-54).
7. **Vérifier** : `https://ael.tennisenligne.ca/sign-in` répond ; une connexion complète (AEL → IdP → login TEL → bridge →
   AEL) arrive connectée avec le club et la photo ; un joueur non éligible arrive sur `/access-denied` ; les journaux ne
   contiennent ni `code`, ni `state`, ni clé d'API. Si le navigateur boucle en redirections, l'App Service n'est pas reconnu
   comme proxy : ajouter son adresse de pair à `Hosting__ForwardedHeaders__KnownNetworks__22` (voir les plages d'`appsettings.json`).

## Déploiement IIS

```powershell
.\deploy\Deploy-IIS.ps1
```

Le script publie en Release, copie vers le site IIS (`-Destination`, par défaut
`C:\inetpub\webbist-ael`) sans écraser `appsettings*.json`, `web.config` ni `logs`, puis vérifie
`-HealthUrl`. Les vraies images de marque sont conservées dans `.branding\` à la racine du dépôt,
**ignoré par Git**, avec **un sous-dossier par client** qui reprend l'arborescence de `wwwroot`
(`images\logo.png`, `images\photoDefault.jpg`, `favicon.ico`, `favicon.png`) ; elles remplacent les
images génériques lors du déploiement. Passer le sous-dossier du client à `-BrandingPath`, et définir
`BrandingPath` vers ce sous-dossier dans chaque profil de publication Visual Studio. Si le dossier
n'existe pas, les images génériques sont déployées.
