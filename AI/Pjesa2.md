# Pjesa 2: Deploy në Azure App Service me Azure MCP

> **Kohëzgjatja:** rreth 1.5–2 orë · **Parakushte:** Pjesa 1 e përfunduar (aplikacion MVC në GitHub), llogari **Azure for Students**

## Përmbajtja

0. [Hyrje: çfarë po e çojmë në Azure?](#0-hyrje-çfarë-po-e-çojmë-në-azure)
1. [Hapat](#1-hapat)
2. [Siguria dhe kostoja](#2-siguria-dhe-kostoja)
3. [Gabime të shpeshta](#3-gabime-të-shpeshta)
4. [Pyetje kontrolli](#4-pyetje-kontrolli-pjesa-2)
5. [Dorëzimi përfundimtar](#5-dorëzimi-përfundimtar)

---

## 0. Hyrje: çfarë po e çojmë në Azure?

Aplikacioni juaj tani punon vetëm në kompjuterin tuaj (`localhost`). Që ta shohë kushdo, duhet të **ekzekutohet në një server** të lidhur me internetin. Këtë e bën **Azure App Service**: një shërbim ku ngarkoni aplikacionin dhe Azure kujdeset për serverin, sistemin operativ, HTTPS-in dhe adresën publike.

![Resurset në Azure](img/azure-deploy.svg)

| Resursi | Çfarë është | Çfarë deplojohet |
|---|---|---|
| **Resource group** | "kuti" logjike që mban resurset e një projekti. Fshije kutinë dhe fshihet gjithçka brenda | asgjë (vetëm organizim) |
| **App Service plan** | përcakton **serverin**: sistemin (Linux), madhësinë dhe çmimin. Ne zgjedhim **Free F1** | asgjë |
| **Web App** | aplikacioni juaj që ekzekutohet mbi planin | **kodi i aplikacionit** (rezultati i `dotnet publish`) |

> 💡 **Sqarim:** nuk përdorim Azure SQL. Aplikacioni ka **SQLite**, një skedar `todo.db` që krijohet vetë në serverin e Web App. Kjo e thjeshton shumë ushtrimin dhe shmang problemet me kuotat e SQL që patëm në ushtrimin e kaluar. Kompromisi: në planin falas të dhënat mund të humbasin kur aplikacioni ri-deplojohet. Për ushtrimin është e pranueshme; në projekt real do të përdornim Azure SQL.

**Si e bën Azure MCP deploy-n?** Ju i thoni Copilot-it çfarë doni; ai përdor **mjetet e Azure MCP** (listimi i subscriptions dhe resource groups, App Service, planifikimi i deploy-t, `azd`) dhe, kur duhet, komandat `az` ose `azd` në terminal. **Ju miratoni çdo veprim.**

---

## 1. Hapat

### Hapi 1: Llogaria Azure for Students

**Nëse nuk jeni regjistruar ende:**

1. Hapni [azure.microsoft.com/free/students](https://azure.microsoft.com/free/students) dhe klikoni **Activate now**.
2. Hyni me **emailin e UNT** (emaili akademik). Nëse nuk keni llogari Microsoft me atë email, krijojeni.
3. Verifikoni statusin e studentit (Microsoft dërgon një kod në emailin akademik).
4. Zakonisht jepen **100 USD kredit**, pa kartë krediti.

**Kontrolli:** hapni [portal.azure.com](https://portal.azure.com) → **Subscriptions**. Duhet të shihni **Azure for Students** me status *Active*.

> 💡 **Sqarim:** Azure for Students dhe GitHub Student Pack janë **dy programe të ndara**, me regjistrim të ndarë. Student Pack ju dha Copilot; Azure for Students ju jep kreditin për Azure. Nëse verifikimi me emailin e UNT dështon, më shkruani menjëherë në Classroom.

> 🔁 **Nëse nuk arrin ta aktivizosh Azure:** më njofto në Classroom. Kryej Hapin 4 (`dotnet publish`) dhe aq sa mundesh nga Hapat 2–3, pastaj kalo te [Pjesa 3](Pjesa3.md), e cila ka alternativën **"vetëm CI"** pa Azure (Hapi 12). Screenshots S3–S6 zëvendësohen me ato të alternativës.

### Hapi 2: Instalo Azure CLI dhe Azure Developer CLI

Në terminal:

```powershell
winget install Microsoft.AzureCLI
winget install Microsoft.Azd
```

Mbylle dhe hape VS Code, pastaj hyr në Azure:

```powershell
az login
az account show --query "{emri:name, id:id}" -o table
```

`az login` hap shfletuesin. Hyni me llogarinë e Azure for Students. Komanda e dytë duhet të shfaqë subscription-in **Azure for Students**.

> **Çfarë duhet të shohësh:** `az --version` tregon `azure-cli 2.x` dhe `azd version` tregon `azd version 1.x`. Pas `az login` dhe `az account show` del një tabelë me kolonat **Emri** dhe **Id**, ku emri është **Azure for Students**. Nëse shfaqet emër tjetër (psh. subscription i punës), ndërroje me `az account set --subscription "Azure for Students"`.
>
> ![Hapi 2: versionet e az dhe azd (nga një ekzekutim real)](img/pjesa2/p2-cli.png)
>
> Nëse del mesazh që ka version më të ri (*update available*), nuk është gabim.

### Hapi 3: Instalo dhe lidh Azure MCP

1. **Extensions** → kërko **Azure MCP Server** → *Install*. (Rruga alternative: shtoje manualisht në `.vscode/mcp.json`, shih më poshtë; kërkon të kesh [Node.js LTS](https://nodejs.org) të instaluar.)
2. Hap Chat → **Agent** → **Configure Tools**. Duhet të shohësh mjetet e **Azure MCP** (grupe si `group_list`, `subscription_list`, `appservice`, `deploy`...).
3. Provo:

   ```
   Përdor Azure MCP dhe listo subscription-et e mia dhe resource group-et që kam.
   ```

   Nëse nuk të hyn automatikisht, Copilot të kërkon të kyçesh në Azure përmes shfletuesit. Nëse je kyçur me `az login`, zakonisht nuk të kërkon sërish.

> 📸 **S1: mjetet e Azure MCP dhe rezultati i testit.**
> **Çfarë duhet të shohësh:** te **Configure Tools** një grup **Azure MCP** me dhjetëra mjete (`subscription_list`, `group_list`, `appservice`, `deploy`...). Në Chat: kutia **Allow** për mjetin, pastaj një listë me subscription-in **Azure for Students** dhe resource group-et (mund të jetë bosh ose vetëm `NetworkWatcherRG` nëse je i ri). Nëse Copilot përgjigjet me komanda `az` që duhet t'i ekzekutosh vetë, je në **Ask** dhe jo në **Agent**.

Alternativa me `.vscode/mcp.json` (shtohet krah serverit `github` që ke nga Pjesa 1):

```json
{
  "servers": {
    "github": {
      "type": "http",
      "url": "https://api.githubcopilot.com/mcp/"
    },
    "Azure MCP Server": {
      "command": "npx",
      "args": ["-y", "@azure/mcp@latest", "server", "start"]
    }
  }
}
```

> 💡 **Sqarim:** ndryshe nga GitHub MCP (një server në internet), Azure MCP **ekzekutohet në kompjuterin tënd** (si një proces i vogël) dhe përdor kyçjen tënde në Azure. Prandaj Copilot mund të bëjë në Azure vetëm atë që ke të drejtë ta bësh ti.

### Hapi 4: Kontrollo që aplikacioni është gati për Azure

Para deploy-t, kërkoji Copilot-it një **kontroll** (pa ndryshime të mëdha):

```
Kontrollo nëse aplikacioni im është gati për Azure App Service (Linux, .NET 10).
Ekzekuto "dotnet publish -c Release" dhe sigurohu që kalon pa gabime.
Kontrollo që nuk ka sekrete në kod dhe që SQLite krijon skedarin e bazës vetë.
Mos ndrysho logjikën e aplikacionit. Më trego çfarë gjete para se të ndryshosh diçka.
```

> 💡 **Sqarim:** `dotnet publish -c Release` është komanda që ndërton aplikacionin në formën që ngarkohet në server (skedarët e kompiluar dhe `wwwroot`). Nëse ajo dështon lokalisht, do të dështojë edhe në Azure.

> **Çfarë duhet të shohësh:** në terminal, në fund të `dotnet publish`: `TodoApp -> ...\bin\Release\net10.0\publish\` pa asnjë `error`. Copilot duhet të të japë një listë të shkurtër gjetjesh (psh. *"connection string-u është në appsettings.json, OK; nuk ka sekrete"*) dhe të **presë** para se të ndryshojë diçka.

### Hapi 5: Kërko planin e deploy-t (pa krijuar asgjë)

```
Përdor Azure MCP. Dua ta deploj këtë aplikacion në Azure App Service.
Më trego PLANIN para se të krijosh ndonjë resurs:
- emrin e resource group (rg-<emri-i-aplikacionit>)
- App Service plan Linux me nivelin falas Free F1
- Web App me runtime .NET 10 dhe emër unik (p.sh. <aplikacioni>-<emri-im>)
- regjionin: kontrollo cilat regjione i lejon subscription-i im Azure for Students dhe zgjidh një prej tyre
- si do ta deplojosh (azd ose az) dhe çfarë skedarësh do të shtosh në projekt, nëse ka
Mos krijo dhe mos fshi asgjë derisa të të them.
```

Lexo planin. Pyet veten:

- Niveli është **F1** (falas)? Nëse del `B1`, `S1` ose `P1v3`, thuaj: *"Përdor vetëm Free F1."*
- Regjioni është i lejuar për studentët (p.sh. Sweden Central, Poland Central)?
- Emri i Web App është **unik në botë** (bëhet adresa `emri.azurewebsites.net`).

> 📸 **S2: plani i deploy-t.**
> **Çfarë duhet të shohësh:** një listë ose tabelë me 4–5 rreshta: `rg-<emri>`, plan **Linux F1** (jo B1/S1/P1v3), Web App me **DOTNETCORE|10.0**, një regjion i lejuar dhe mënyra e deploy-t (`azd up` ose `az webapp deploy`). Copilot **nuk** duhet të ketë thirrur ende asnjë mjet `create`. Nëse ke parë kuti **Allow** për `create` para se ta miratosh planin, ndalo (butoni katror *Stop*) dhe përsërit promptin.

### Hapi 6: Krijo resurset dhe bëj deploy

Kur plani të duket në rregull:

```
Në rregull. Krijo resurset sipas planit dhe deploj aplikacionin. Në fund më trego adresën publike.
```

Çfarë ndodh (Copilot mund të përdorë `azd` ose `az`, varet nga plani):

1. krijohet **resource group**;
2. krijohet **App Service plan** (F1, Linux);
3. krijohet **Web App** (.NET 10);
4. aplikacioni **publikohet** (`dotnet publish`) dhe **ngarkohet** në Web App;
5. Copilot ta jep adresën `https://<emri>.azurewebsites.net`.

Për çdo komandë dhe thirrje mjeti kërkohet leje. **Lexo çfarë po lejon**, sidomos `az ... create` dhe çdo komandë me `delete`.

Nëse Copilot shton skedarë në projekt (p.sh. `azure.yaml` dhe folderi `infra/`), është normale: janë përshkrimi i resurseve si kod. Rishikoji dhe ruaji në GitHub me PR (Hapi 8).

> 📸 **S3: dritarja e miratimit.**
> **Çfarë duhet të shohësh:** një kuti në Chat me emrin e mjetit ose komandën e plotë (psh. `az webapp create --name ... --plan ... --runtime "DOTNETCORE:10.0"`) dhe butonat **Allow** / **Skip**. Lexo parametrat: emri, `--sku F1`, regjioni. Deploy-i zgjat 2–5 minuta; në fund Copilot shkruan adresën `https://<emri>.azurewebsites.net`.

### Hapi 7: Verifiko që punon

1. Hape adresën në shfletues dhe provo **CRUD**: shto, ndrysho, fshi.
2. Në [portal.azure.com](https://portal.azure.com) → **Resource groups** → grupi yt: duhet të shohësh **App Service plan** dhe **Web App**.
3. Nëse del gabim (p.sh. *HTTP Error 500.30* ose faqe e bardhë):

   ```
   Aplikacioni në Azure jep gabim. Përdor Azure MCP ose az për të marrë log-et e Web App
   dhe gjej shkakun. Shpjego çfarë gjete para se të ndryshosh diçka.
   ```

> 💡 **Sqarim:** ndonjëherë faqja e parë ngarkohet ngadalë (30–60 sekonda). Plani falas F1 e "fle" aplikacionin kur nuk përdoret dhe e zgjon në kërkesën e parë. Nuk është gabim.

> 📸 **S4: resource group-i në portal.** 📸 **S5: aplikacioni live.**
> **Çfarë duhet të shohësh:**
> - Në portal, te `rg-<emri>`: **dy** resurse, një me llojin *App Service plan* dhe një me llojin *App Service*, në të njëjtin regjion. Nëse ke përdorur `azd`, mund të ketë edhe *Log Analytics* / *Application Insights*: pyet Copilot-in pse u krijuan.
> - Në shfletues: shiriti i adresës tregon `https://<emri>.azurewebsites.net` (jo `localhost`) dhe lista e aplikacionit tënd. Shto një rekord: duhet të ruhet edhe pas rifreskimit.

### Hapi 8: Ndrysho, ruaj në GitHub dhe ri-deploj

Ky është cikli real i punës:

1. Kërko një ndryshim të vogël: *"Shto në faqen kryesore numrin total të rekordeve."*
2. Provoje lokalisht (`dotnet run`).
3. Ruaje në GitHub: degë e re, commit, push dhe **Pull Request me GitHub MCP**; bashkoje (si te Pjesa 1, Hapi 9c).
4. Ri-deploj:

   ```
   Ri-deploj versionin e ri të main në të njëjtin Web App në Azure. Mos krijo resurse të reja.
   ```

5. Rifresko adresën në shfletues: ndryshimi duhet të duket.

> 📸 **S6: ndryshimi i ri në Azure.**
> **Çfarë duhet të shohësh:** faqja në `azurewebsites.net` me ndryshimin e ri (psh. *"Gjithsej: 3"*). Nëse ndryshimi nuk duket, provo `Ctrl+F5`; nëse ende jo, pyet Copilot-in nëse deploy-i u krye mbi degën `main` të përditësuar.

### Hapi 9: Pastrimi

Resurset në planin F1 janë falas, por për zakon të mirë **fshijini kur nuk ju duhen më**. Mbajini derisa të vlerësohet detyra (që ta shoh), pastaj:

```
Fshi resource group rg-<emri> me të gjitha resurset brenda tij. Para se ta bësh, listo çfarë ndodhet brenda dhe prit konfirmimin tim.
```

Konfirmo **vetëm** pasi ta kesh lexuar listën. Verifiko në portal që grupi nuk ekziston më.

### Hapi 10: Screenshots për dorëzim

| # | Çka | Hapi |
|---|---|---|
| **S1** | Lista e mjeteve të **Azure MCP** në Chat dhe rezultati i komandës së testit | 3 |
| **S2** | **Plani i deploy-t** që propozoi Copilot | 5 |
| **S3** | Dritarja ku **miraton** një veprim të Azure MCP | 6 |
| **S4** | **Resource group-i në portal** me App Service plan dhe Web App | 7 |
| **S5** | Aplikacioni **live** në shfletues (shihet adresa `azurewebsites.net`) | 7 |
| **S6** | Ndryshimi i ri i ri-deploj-uar | 8 |

> ⚠️ **Mos shfaq ID-në e subscription-it** ose emailin në screenshots. Prije ose mbuloje para se ta dorëzosh.

---

## 2. Siguria dhe kostoja

- **Mos ngjit** kurrë publish profile, çelësa ose connection strings në prompt dhe **mos i bëj commit** në GitHub.
- **Mos përdor "Always allow"** për veprimet që krijojnë ose fshijnë resurse. Merr vendimin çdo herë.
- **Kujdes me kreditin:** Free F1 nuk kushton, por nëse Copilot zgjedh një nivel më të lartë (B1, S1...), kredita zvogëlohet. Kontrollo planin para se të aprovosh.
- **Fshi resurset** kur përfundon vlerësimi. Kontrollo **Cost Management** në portal një herë.
- Veprimet e Azure MCP ekzekutohen me **të drejtat e tua**: ajo që mund ta bësh ti, mund ta bëjë edhe AI. Prandaj lexo çdo komandë.

---

## 3. Gabime të shpeshta

| Simptoma | Shkaku i mundshëm | Zgjidhja |
|---|---|---|
| `RequestDisallowedByPolicy` ose "region not allowed" | Azure for Students lejon vetëm disa regjione | Pyet Copilot cilat regjione lejohen dhe zgjidh njërin (p.sh. Sweden Central, Poland Central) |
| `Quota exceeded` / mungon kuota për F1 | kufiri i planeve falas për regjion | Provo regjion tjetër; një subscription ka kufi për planet F1 |
| "Name already exists" | emri i Web App është marrë nga dikush tjetër | Shto emrin ose një numër në fund (emra unikë globalisht) |
| Runtime .NET 10 nuk gjendet | regjioni ose versioni i CLI është i vjetër | `az upgrade`; provo regjion tjetër; pyet Copilot cilat runtime-e ka App Service |
| HTTP 500.30 / aplikacioni nuk niset | gabim në nisje (versioni i runtime, skedari SQLite) | Kërko log-et (Hapi 7); kontrollo që runtime është .NET 10 |
| Faqja e parë ngarkohet shumë ngadalë | F1 e fle aplikacionin | Prit 30–60 sekonda; është normale |
| `az` ose `azd` nuk njihet | mjetet nuk u instaluan ose terminali nuk u rihap | Instalo me `winget`, rihap VS Code |
| Mjetet e Azure nuk shfaqen | në **Ask**, ose serveri nuk është nisur | Kalo në **Agent**, kontrollo *Configure Tools* ose rinis serverin |
| Kyçja në Azure skadoi | token i vjetër | `az login` përsëri |
| Të dhënat u zhdukën pas ri-deploj | SQLite në F1 nuk ruhet përgjithmonë | Është e pritshme për ushtrimin; në projekt real përdor Azure SQL |

---

## 4. Pyetje kontrolli (Pjesa 2)

**1.** Cili është ndryshimi mes **App Service plan** dhe **Web App**? Cili prej tyre përmban kodin tuaj?

<details>
<summary>Përgjigja</summary>

Plani përcakton **serverin** (sistemi, madhësia, çmimi). Web App është **aplikacioni** që ekzekutohet mbi plan dhe përmban kodin tuaj. Në një plan mund të ketë disa Web App.

</details>

**2.** Pse kemi nevojë për **resource group** dhe çfarë përfitojmë prej tij?

<details>
<summary>Përgjigja</summary>

Është "kutia" logjike e resurseve të një projekti. Përfitimi: i shohim bashkë, kontrollojmë kostot dhe, kur mbaron projekti, **fshijmë kutinë** dhe fshihen të gjitha resurset brenda.

</details>

**3.** Cili është ndryshimi mes GitHub MCP dhe Azure MCP për sa i përket vendit ku ekzekutohen dhe të drejtave që përdorin?

<details>
<summary>Përgjigja</summary>

GitHub MCP është një server në internet që përdor autorizimin tënd GitHub. Azure MCP ekzekutohet lokalisht në kompjuterin tënd dhe përdor kyçjen tënde në Azure. Në të dyja rastet vlen se **AI mund të bëjë vetëm atë që ke të drejtë ta bësh ti**.

</details>

**4.** Pse kërkojmë nga Copilot **planin e deploy-t** para se të krijojë resurset?

<details>
<summary>Përgjigja</summary>

Që të kontrollojmë nivelin (F1 vs. i paguar), regjionin, emrat dhe mënyrën e deploy-t **para** se të krijohet ose kushtojë diçka. Është më e sigurt të ndalesh në plan sesa të pastrosh pasojat.

</details>

**5.** Çfarë ndodh me të dhënat SQLite kur aplikacioni ri-deplojohet në F1, dhe cili është zgjidhja në praktikë?

<details>
<summary>Përgjigja</summary>

Skedari `todo.db` ruhet në sistemin e skedarëve të Web App dhe mund të humbasë gjatë ri-deploj-it ose rinisjes. Në praktikë përdorim një bazë të jashtme të menaxhuar (p.sh. Azure SQL), që e ka jetën e vet ndarazi nga aplikacioni.

</details>

**6.** Pse nuk duhet të ruajmë *publish profile* ose çelësa në GitHub?

<details>
<summary>Përgjigja</summary>

Kushdo që e ka mund të deplojojë ose të ndryshojë aplikacionin tënd në Azure. Skedarët në repo publike janë të dukshëm për të gjithë dhe mbeten në historik edhe pasi i fshin. Sekretet ruhen te App Settings ose Key Vault.

</details>

**7.** Pse nuk duhet të përdorësh "Always allow" për veprimet e Azure MCP?

<details>
<summary>Përgjigja</summary>

Sepse mjeti mund të krijojë resurse me kosto ose të fshijë resurse pa pyetur më. Duhet ta shohësh çdo veprim që ndryshon gjendjen, sidomos fshirjet.

</details>

**8.** Aplikacioni në Azure jep HTTP 500.30. Cilat janë hapat e tu të parë?

<details>
<summary>Përgjigja</summary>

Marr **log-et** e Web App (përmes Copilot/Azure MCP ose `az webapp log tail`), kontrolloj që runtime është .NET 10 dhe që aplikacioni niset lokalisht pa gabim në Release. Pastaj e rregulloj shkakun, jo simptomën, dhe ri-deploj.

</details>

**9.** Si lidhen GitHub dhe Azure në ciklin e punës tuaj sot, dhe çfarë do të automatizonim në një projekt real?

<details>
<summary>Përgjigja</summary>

Sot: kodi ruhet në GitHub me PR dhe pastaj deplojohet manualisht (me Copilot) në Azure. Në projekt real e automatizojmë me **CI/CD** (p.sh. GitHub Actions): çdo bashkim në `main` ndërton, teston dhe deploj automatikisht.

</details>

---

## 5. Dorëzimi përfundimtar

| Çfarë | Detaje |
|---|---|
| **Linku i repo-s në GitHub** | kodi final (me PR-të e bashkuara) |
| **Linku i aplikacionit në Azure** | `https://<emri>.azurewebsites.net`, duhet të punojë gjatë vlerësimit |
| **Screenshots** | 6 nga Pjesa 1 (S1–S6) + 6 nga Pjesa 2 (S1–S6) |
| **Reflektim (6–8 fjali)** | çfarë bëri mirë AI, ku gabonte, çfarë korrigjove ti, çfarë do bësh ndryshe herën tjetër |

**Vlerësimi (orientues):**

| Kriteri | Pesha |
|---|---|
| Aplikacioni MVC punon (CRUD, validim, SQLite) | 25% |
| Prompte të qarta dhe rishikim kritik i kodit (screenshots) | 25% |
| GitHub me MCP: repo, degë, PR | 20% |
| Deploy në Azure App Service me Azure MCP | 20% |
| Reflektimi dhe kuptimi i kodit | 10% |

⬅️ [Kthehu te Pjesa 1](Pjesa1.md) · ➡️ [Vazhdo me Pjesën 3: Spec-Driven Development](Pjesa3.md)
