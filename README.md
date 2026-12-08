# Slice House - Pizza Store on Sitecore MVC

A demo pizza ordering website built with **Sitecore 10.4** and **ASP.NET MVC 5** on **.NET Framework 4.8**.

Customers can:

- browse the pizza menu (each pizza is a Sitecore content item)
- pick a size (Small / Medium / Large) and quantity
- add to cart, change quantities, remove items
- check out with delivery details and a **dummy payment** (no real card is ever charged)
- see an order confirmation with an order number and transaction id

---

## Table of contents

1. [Prerequisites](#1-prerequisites)
2. [Get the code](#2-get-the-code)
3. [Restore NuGet packages and build](#3-restore-nuget-packages-and-build)
4. [Point the publish profile at your Sitecore instance](#4-point-the-publish-profile-at-your-sitecore-instance)
5. [Deploy the code](#5-deploy-the-code)
6. [Install the Sitecore items package](#6-install-the-sitecore-items-package)
7. [Publish in Sitecore](#7-publish-in-sitecore)
8. [Test the site](#8-test-the-site)
9. [Troubleshooting](#9-troubleshooting)
10. [How the code is organised](#10-how-the-code-is-organised)
11. [Uninstall / rollback](#11-uninstall--rollback)

---

## 1. Prerequisites

> [!IMPORTANT]
> **You must have a Sitecore 10.4 instance installed and running locally on your machine (IIS)
> before you start.** This repository does **not** install Sitecore for you.

| Requirement | Details |
|---|---|
| **Sitecore 10.4 (local)** | XM or XP topology, installed on your machine with SIA (Sitecore Install Assistant) or SIF. You must be able to open `https://<your-instance>/sitecore` and log in. |
| **Sitecore admin login** | An administrator account (e.g. `admin`) to install packages and publish. |
| **Write access to the webroot** | e.g. `C:\inetpub\wwwroot\<your-instance>`. Run Visual Studio **as Administrator** if publishing fails with "access denied". |
| **Visual Studio 2022** | With the *ASP.NET and web development* workload. |
| **.NET Framework 4.8 Developer Pack** | Normally installed with Visual Studio. |
| **NuGet** | Built into Visual Studio. Internet access to `nuget.org` and the Sitecore feed (`sitecore.myget.org`) is required for the first restore. |
| **Git** (optional) | To clone the repository. You can also download it as a ZIP from GitHub. |

**Find your instance name and webroot** (you need them in step 4). In PowerShell:

```powershell
& "$env:windir\system32\inetsrv\appcmd.exe" list vdir
```

Look for your Sitecore content site, e.g. `VDIR "myinstance/" (physicalPath:C:\inetpub\wwwroot\myinstance)`.
For an **XM/XP scaled** install use the **CM** site (e.g. `myinstanceCM`).

---

## 2. Get the code

```powershell
git clone https://github.com/kbhdeveloper/pizza-store-sitecore.git
cd pizza-store-sitecore
```

Or on GitHub click **Code -> Download ZIP** and extract it.

Repository layout:

```
SampleMvc.sln                         Visual Studio solution
NuGet.config                          Adds the Sitecore NuGet feed
SampleMvc/                            The MVC web project (code, views, config, CSS)
sitecore-package/PizzaStore-1.0.zip   Sitecore items package (templates, pizzas, pages, renderings)
```

---

## 3. Restore NuGet packages and build

1. Open `SampleMvc.sln` in Visual Studio 2022.
2. Right-click the solution -> **Restore NuGet Packages**.
3. Build: **Build -> Build Solution** (`Ctrl+Shift+B`). It should end with `Build succeeded`.

If the build fails with *"This project references NuGet package(s) that are missing on this computer"*,
the project uses `packages.config`, so restore with NuGet CLI from the repository root:

```powershell
nuget restore SampleMvc\packages.config -PackagesDirectory packages
```

> [!TIP]
> No `nuget.exe`? Download it: `Invoke-WebRequest https://dist.nuget.org/win-x86-commandline/latest/nuget.exe -OutFile nuget.exe`
> and run `.\nuget.exe restore ...` instead.

---

## 4. Point the publish profile at your Sitecore instance

Open `SampleMvc/Properties/PublishProfiles/SampleMvc.pubxml` and change **two values** to match **your** instance:

```xml
<publishUrl>C:\inetpub\wwwroot\YOUR-INSTANCE</publishUrl>
...
<SiteUrlToLaunchAfterPublish>https://YOUR-INSTANCE/</SiteUrlToLaunchAfterPublish>
```

Leave the `ExcludeFilesFromDeployment` line as it is:

```xml
<ExcludeFilesFromDeployment>bin\Sitecore.*;bin\System.Web.*;bin\Microsoft.*;bin\roslyn\**;bin\*.xml;bin\SampleMvc.dll.config;Web.config;Views\web.config;packages.config</ExcludeFilesFromDeployment>
```

> [!WARNING]
> **Why this matters:** the project compiles against older Sitecore/MVC reference DLLs from NuGet.
> Copying those DLLs or the project's `Web.config` over your Sitecore 10.4 instance **will break Sitecore**.
> The exclusion list makes sure only the pizza store files are deployed.

---

## 5. Deploy the code

In Visual Studio: right-click the **SampleMvc** project -> **Publish...** -> select profile **SampleMvc** -> **Publish**.

Or from a *Developer PowerShell for VS*:

```powershell
msbuild SampleMvc\SampleMvc.csproj /p:Configuration=Debug /p:DeployOnBuild=true /p:PublishProfile=SampleMvc
```

**Verify** these files now exist in your webroot:

```
bin\SampleMvc.dll
App_Config\Include\zzz.SampleMvc.Pizza.config
Views\Shared\Pizza Layout.cshtml
Views\Pizza\Menu.cshtml, Cart.cshtml, Checkout.cshtml, Confirmation.cshtml, _Summary.cshtml
assets\pizza\pizza.css
```

Sitecore restarts automatically when `bin` or `App_Config` changes. The first request afterwards can take a minute.

---

## 6. Install the Sitecore items package

> [!CAUTION]
> **Back up first.** This package **overwrites `/sitecore/content/Home`** (its title and presentation are
> replaced with the pizza menu). Install on a development instance, or create a package of your current
> `Home` item before continuing.

1. Log in to `https://YOUR-INSTANCE/sitecore` as an administrator.
2. Open **Desktop** (Launchpad -> **Desktop**).
3. Click the Sitecore start button -> **Development Tools -> Installation Wizard**.
4. Click **Upload package**, browse to `sitecore-package/PizzaStore-1.0.zip`, upload it.
5. Select `PizzaStore-1.0.zip` and click **Next** -> **Install**.
6. When asked *"Item being installed already exists in database"*, choose **Overwrite** and tick **Apply to all**.
7. Click **Close** when the wizard finishes.

The package installs:

| Item | Purpose |
|---|---|
| `/sitecore/templates/Pizza Store/Pizza` | Template with fields Title, Description, Price, Badge, Image |
| `/sitecore/content/Pizza Data` | 8 sample pizzas |
| `/sitecore/content/Home` | Menu page (Pizza Layout + Pizza Menu rendering) |
| `/sitecore/content/Home/cart`, `checkout`, `confirmation` | Cart, checkout and confirmation pages |
| `/sitecore/layout/Layouts/Pizza Layout` | MVC layout -> `/Views/Shared/Pizza Layout.cshtml` |
| `/sitecore/layout/Renderings/Pizza/*` | Controller renderings -> `PizzaController` actions Menu, Cart, Checkout, Confirmation |

---

## 7. Publish in Sitecore

1. Open the **Content Editor**.
2. **Publish** tab -> **Publish** dropdown -> **Publish site**.
3. Choose **Smart publish**, tick all languages, target **Internet** (web), click **Publish**.

> [!NOTE]
> On XM/XP **scaled** topologies the CD server reads from the `web` database, so publishing is required
> for the site to appear. On a single-instance (XM0/XP0) install, publishing is still needed because the
> `website` site reads from `web`.

---

## 8. Test the site

Browse to `https://YOUR-INSTANCE/`.

1. **Menu** - the pizza grid loads with sizes and prices.
2. Choose a size, set quantity, click **Add to cart** - the cart badge in the header updates.
3. **Cart** (`/cart`) - change quantities, remove items, see subtotal, delivery ($2.99), tax (13%), total.
4. **Checkout** (`/checkout`) - fill in delivery details and use a test card:

| Card number | Result |
|---|---|
| `4242 4242 4242 4242` | Approved |
| `4000 0000 0000 0002` | Declined |

Use any **future** expiry in `MM/YY` format (e.g. `12/29`) and any 3-digit CVV.

5. **Confirmation** (`/confirmation`) - order number, estimated delivery time and receipt.
   The order is also written to the Sitecore log (`App_Data\logs\log.*.txt`) as `[PizzaStore] Order PZ-...`.

**Managing pizzas:** edit, add or remove items under `/sitecore/content/Pizza Data` (insert from template
`/sitecore/templates/Pizza Store/Pizza`), set an image in the **Image** field, then publish.

---

## 9. Troubleshooting

| Symptom | Cause / fix |
|---|---|
| Build error: NuGet packages missing | Run `nuget restore SampleMvc\packages.config -PackagesDirectory packages` (step 3). |
| Publish fails: *access denied* | Run Visual Studio as Administrator, or give your user write access to the webroot. |
| Whole Sitecore site breaks after publish (YSOD about assembly versions) | Sitecore/MVC DLLs or `Web.config` were deployed. Check the `ExcludeFilesFromDeployment` line (step 4) and restore those files from your Sitecore install. |
| Home page shows *"The layout for the requested document was not found"* or the old page | Package not installed or site not published. Repeat steps 6-7. |
| Error *"Could not create controller"* / `PizzaController` not found | `bin\SampleMvc.dll` is missing in the webroot. Repeat step 5. |
| `404` on **Add to cart** (`/pizza-api/AddToCart`) | `App_Config\Include\zzz.SampleMvc.Pizza.config` is missing. Repeat step 5, then recycle the app pool. |
| Compilation error about `Sitecore.Mvc.Analytics` | You are using an old layout with `VisitorIdentification()`. The provided `Pizza Layout.cshtml` does not use it. |
| *"No pizzas found"* on the menu | `/sitecore/content/Pizza Data` is not published to `web`. Publish it. |
| Cart empties on every request | Session state is disabled for the site. Sitecore's default `InProc` session is required. |
| *Anti-forgery token* error when adding to cart | Browser blocked cookies, or the page was cached. Reload the page and try again. |

Logs: `C:\inetpub\wwwroot\YOUR-INSTANCE\App_Data\logs\`.

---

## 10. How the code is organised

| MVC piece | Location |
|---|---|
| Models | `SampleMvc/Models/PizzaModels.cs` - Pizza, Cart, CartLine, CheckoutModel, Order |
| Page controller (Sitecore controller renderings) | `SampleMvc/Controllers/PizzaController.cs` |
| Form post controller (`/pizza-api/{action}`) | `SampleMvc/Controllers/PizzaApiController.cs` |
| Route registration | `SampleMvc/Pipelines/RegisterPizzaRoutes.cs` + `SampleMvc/App_Config/Include/zzz.SampleMvc.Pizza.config` |
| Services | `SampleMvc/Services/PizzaServices.cs` - reads pizzas from Sitecore, session cart, dummy payment gateway |
| Views | `SampleMvc/Views/Pizza/*.cshtml`, `SampleMvc/Views/Shared/Pizza Layout.cshtml` |
| Styles | `SampleMvc/assets/pizza/pizza.css` |

**Request flow:** Sitecore resolves the URL to a content item (e.g. `/cart` -> `/sitecore/content/Home/cart`),
renders **Pizza Layout**, and the `main` placeholder runs the controller rendering, which calls
`PizzaController.Cart()` -> returns `Views/Pizza/Cart.cshtml` with the `Cart` model.
Forms post to `/pizza-api/...` (`PizzaApiController`) and redirect back to the page.

**Limitations:** orders are stored only in session and the log (no database); tax rate, delivery fee and
size multipliers are constants in `PizzaModels.cs`; the payment gateway is a dummy for demo purposes only.

---

## 11. Uninstall / rollback

1. Delete from the webroot: `bin\SampleMvc.dll`, `bin\SampleMvc.pdb`, `App_Config\Include\zzz.SampleMvc.Pizza.config`,
   `Views\Pizza\`, `Views\Shared\Pizza Layout.cshtml`, `assets\pizza\`.
2. In the Content Editor delete `/sitecore/templates/Pizza Store`, `/sitecore/content/Pizza Data`,
   `/sitecore/content/Home/cart|checkout|confirmation`, `/sitecore/layout/Layouts/Pizza Layout`,
   `/sitecore/layout/Renderings/Pizza`.
3. Restore your original `Home` item (from your backup package or the Recycle Bin), then **Publish site**.

