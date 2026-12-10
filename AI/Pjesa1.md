# Pjesa 1: Zhvillim me AI — GitHub Copilot dhe GitHub MCP

> **Kohëzgjatja:** rreth 2 orë · **Parakushte:** llogari GitHub me **Student Pack** të aktivizuar, **VS Code**, internet

## Përmbajtja

0. [Hyrje: çfarë ndryshon kur punojmë me AI](#0-hyrje-çfarë-ndryshon-kur-punojmë-me-ai)
1. [Çfarë është MCP?](#1-çfarë-është-mcp)
2. [Cikli i punës](#2-cikli-i-punës)
3. [Hapat](#3-hapat)
4. [Siguria dhe etika](#4-siguria-dhe-etika)
5. [Gabime të shpeshta](#5-gabime-të-shpeshta)
6. [Pyetje kontrolli](#6-pyetje-kontrolli-pjesa-1)
7. [Ç'dorëzohet nga Pjesa 1](#7-çdorëzohet-nga-pjesa-1)

---

## 0. Hyrje: çfarë ndryshon kur punojmë me AI

Deri tani e keni shkruar kodin **vetë**, rresht pas rreshti. Tani do të mësoni një mënyrë tjetër pune: i shpjegoni **qëllimin** një asistenti AI (**GitHub Copilot**), ai propozon dhe shkruan kodin, ndërsa ju **drejtoni, rishikoni dhe vendosni**.

| | Si punuam deri tani | Me AI (kjo detyrë) |
|---|---|---|
| Kush e shkruan kodin | ti, rresht pas rreshti | Copilot, sipas promptit tënd |
| Roli yt | programues | **drejtues + rishikues** (si një lider ekipi) |
| Aftësia kyçe | sintaksa, dokumentacioni | **prompt i qartë** + **leximi kritik i kodit** |
| Rreziku kryesor | gabime të vogla | kod që duket i saktë por nuk është, ose që nuk e kupton |

> 💡 **Sqarim:** AI **nuk e zëvendëson** njohjen e MVC, EF Core apo HTTP që mësuat deri tani. Përkundrazi: pa to nuk mund ta vlerësosh kodin që të jep. Kush e di MVC e përdor Copilot-in 10 herë më shpejt dhe më saktë se kush nuk e di.

### 0.1 Mënyrat e Copilot Chat në VS Code

| Mënyra | Çfarë bën | Kur e përdorim |
|---|---|---|
| **Ask** | përgjigjet te pyetjet, **nuk ndryshon asgjë** | të kuptosh kodin, të pyesësh "pse?" |
| **Edit** | ndryshon skedarët që ti e zgjedh | ndryshime të vogla e të kontrolluara |
| **Agent** | **planifikon vetë**, krijon skedarë, ekzekuton komanda në terminal, thërret mjete (MCP) dhe e korrigjon vetveten | detyra me shumë hapa: krijimi i projektit, Git, deploy |

Në këtë detyrë do ta përdorni kryesisht **Agent**. Emrat e butonave mund të ndryshojnë pak sipas versionit të VS Code, por logjika mbetet e njëjtë.

---

## 1. Çfarë është MCP?

**MCP (Model Context Protocol)** është një protokoll i hapur që i lejon modelit AI të përdorë **mjete të jashtme** në mënyrë të standardizuar. Pa MCP, Copilot mund vetëm të **shkruajë tekst e kod**. Me MCP, ai mund edhe të **veprojë**: të krijojë një repo në GitHub, të hapë një Pull Request, ose të krijojë një Web App në Azure.

![Arkitektura Copilot + MCP](img/mcp-arkitektura.svg)

| Pjesa | Roli |
|---|---|
| **VS Code + Copilot Chat** | këtu shkruan ti promptin dhe ti miraton çdo veprim |
| **Modeli (LLM)** | kupton promptin, bën planin dhe zgjedh cilin mjet ta thërrasë |
| **MCP server** | një "adaptor" që i shpjegon modelit çfarë mjetesh ka (p.sh. `create_repository`, `create_pull_request`) dhe i ekzekuton ato |
| **GitHub / Azure** | sistemet reale ku ndodhin ndryshimet |

Dy MCP serverat që do t'i përdorim:

- **GitHub MCP** (Pjesa 1): për repo, branch, commit dhe Pull Request.
- **Azure MCP** (Pjesa 2): për resurset në Azure dhe deploy-n.

> 💡 **Sqarim:** MCP serveri nuk është "mendja" e AI-së. Është vetëm një **tavolinë me mjete**. Modeli vendos cilin mjet ta marrë, por **ti e miraton** çdo thirrje (shfaqet një dritare "Allow"). Lexoje para se ta shtypësh.

---

## 2. Cikli i punës

![Cikli i punës me AI](img/cikli.svg)

1. **Prompt:** thuaj çfarë do dhe me çfarë kufizimesh.
2. **Plan:** kërko që Copilot të propozojë hapat para se të shkruajë kod.
3. **Kod:** Agent krijon skedarët.
4. **Build + Run:** provo vërtet aplikacionin (`dotnet build`, `dotnet run`).
5. **Rishikim:** lexo ndryshimet (diff) dhe korrigjo me prompt të ri.
6. **GitHub:** commit, push dhe Pull Request (përmes MCP).
7. **Azure:** deploy (Pjesa 2).

> ⚠️ **Rregulli i artë:** kodi që gjeneron AI është **kodi yt**. Ti e dorëzon, ti përgjigjesh për të. Nuk e pranon pa e lexuar dhe pa e provuar.

---

## 3. Hapat

### Hapi 1: Kontrollo që Copilot punon

1. Hap **VS Code**. Në shiritin e sipërm duhet të shohësh ikonën e **Copilot** (ose hap panelin Chat me `Ctrl+Alt+I`).
2. Nëse nuk e ke: **Extensions** (`Ctrl+Shift+X`) → kërko **GitHub Copilot** → *Install*. Pastaj **Sign in** me llogarinë GitHub që ka Student Pack.
3. Kontrollo planin në [github.com/settings/copilot](https://github.com/settings/copilot): duhet të shkruajë **Copilot Pro** (falas për studentët).
4. Në Chat shkruaj:

   ```
   Përshëndetu shkurt në shqip dhe më trego cilin model po përdor.
   ```

   Nëse përgjigjet, je gati.

> 📸 **S1: Chat me përgjigjen e testit.**
> **Çfarë duhet të shohësh:** një përshëndetje të shkurtër në shqip dhe emrin e modelit (psh. *GPT*, *Claude*). Poshtë kutisë së Chat-it shfaqet zgjedhësi i mënyrës (**Ask / Edit / Agent**) dhe i modelit. Nëse nuk shfaqet asgjë ose del butoni *Sign in*, nuk je i hyrë.

> 💡 **Sqarim:** nëse del "You don't have access to Copilot", zakonisht je futur me llogarinë gabim (psh. një GitHub tjetër). Bëj *Sign out* nga ikona e llogarisë (poshtë majtas në VS Code) dhe hyr me llogarinë e duhur. Student Pack ndonjëherë duhet 1 ditë të aktivizohet plotësisht.

### Hapi 2: Instalo mjetet për .NET dhe Git

Hap terminalin në VS Code (`` Ctrl+` ``) dhe kontrollo:

```powershell
dotnet --version     # duhet 10.0.x
git --version
```

> **Çfarë duhet të shohësh:** dy rreshta me versione: i pari nis me **10.0.** (numri i fundit mund të ndryshojë), i dyti `git version 2.x`.
>
> ![Hapi 2: versionet e dotnet dhe git (nga një ekzekutim real)](img/pjesa1/p1-terminali.png)

Nëse `dotnet` nuk gjendet, instaloje:

```powershell
winget install Microsoft.DotNet.SDK.10
```

Mbylle dhe hape përsëri VS Code, pastaj provo `dotnet --version`. Nëse nuk ke Git: `winget install Git.Git`.

Pastaj instalo extension-in **C# Dev Kit** (Extensions → kërko *C# Dev Kit* → Install). Ai të jep ngjyrosje, sugjerime dhe ekzekutim të kodit C# brenda VS Code.

Konfiguro Git-in një herë (përdor emrin dhe emailin tënd):

```powershell
git config --global user.name "Emri Mbiemri"
git config --global user.email "email@shembull.com"
```

> 💡 **Sqarim:** në Visual Studio e keni krijuar projektin me një dritare dhe butona. Në VS Code nuk ka "New Project" të ngjashëm: projekti krijohet me komandën `dotnet new`, dhe e hapni si **folder** (File → Open Folder). Ky është mënyra e punës në Linux, macOS dhe në cloud.

### Hapi 3: Projekti i parë .NET në VS Code (provë e mjedisit)

Para se t'ia lëmë Copilot-it, e provojmë vetë që gjithçka punon. Krijo një folder të ri (psh. `C:\Projektet\AI-Ushtrim`), hape në VS Code (File → Open Folder) dhe në terminal:

```powershell
dotnet new mvc -n MyMvcApp --auth None
cd MyMvcApp
dotnet run
```

Terminali shfaq një adresë si `http://localhost:5xxx`. Hape në shfletues: duhet të shohësh faqen e shabllonit. Ndale me `Ctrl+C`.

> **Çfarë duhet të shohësh:** `The template "ASP.NET Core Web App (Model-View-Controller)" was created successfully.`, pastaj `Now listening on: http://localhost:5xxx` dhe `Application started`. Paralajmërimi i verdhë **`Failed to determine the https port for redirect`** është normal kur nisim vetëm me HTTP: mos e kërko si gabim.
>
> ![Hapi 3: dotnet new mvc dhe dotnet run (nga një ekzekutim real)](img/pjesa1/p1-dotnet-new.png)
>
> Në shfletues hapet faqja e shabllonit me titullin **Welcome**:
>
> ![Hapi 3: faqja e shabllonit MVC (nga një ekzekutim real)](img/pjesa1/p1-shablloni.png)

Pastaj **fshije** folderin `MyMvcApp` (ose lëre mënjanë): projektin e vërtetë do ta krijojë Copilot në Hapin 6. Struktura e një projekti ASP.NET Core është shpjeguar te [University, Pjesa 1, seksioni 0](../Core10/University/Pjesa1.md#0-hyrje-si-duket-një-projekt-aspnet-core-10).

### Hapi 4: Lidh GitHub MCP

1. Në folderin e punës krijo skedarin `.vscode/mcp.json` me këtë përmbajtje:

   ```json
   {
     "servers": {
       "github": {
         "type": "http",
         "url": "https://api.githubcopilot.com/mcp/"
       }
     }
   }
   ```

2. Sipër `"github"` në skedar shfaqet lidhja **Start**. Kliko mbi të. VS Code hap shfletuesin dhe të kërkon të autorizosh qasjen në GitHub (**Authorize**).
3. Hap Chat → zgjidh mënyrën **Agent** → kliko ikonën **Configure Tools** (mjete). Duhet të shohësh listën e mjeteve të `github` (repo, branches, pull requests...).
4. Provo:

   ```
   Përdor GitHub MCP dhe më trego cili është përdoruesi im në GitHub dhe 3 repot më të fundit që kam.
   ```

   Copilot kërkon leje për të thirrur mjetin. Lexo dhe trego **Allow**.

> 📸 **S2: lista e mjeteve të GitHub MCP dhe përgjigjja e Copilot.**
> **Çfarë duhet të shohësh:**
> - Sipër `"github"` në `mcp.json`: pas klikimit **Start** shkruan **Running** dhe numrin e mjeteve (psh. *40+ tools*). Nëse shkruan **Error**, kliko mbi të për log-un.
> - Te **Configure Tools**: një grup **github** me mjete si `get_me`, `search_repositories`, `create_repository`, `create_branch`, `create_pull_request`.
> - Në Chat: një kuti *Run `get_me`* (ose ngjashëm) me butonin **Allow**, pastaj emrin tënd të përdoruesit dhe 3 repo. Nëse Copilot përgjigjet pa thirrur asnjë mjet ("nuk kam qasje..."), je në **Ask** dhe jo në **Agent**.

> 💡 **Sqarim:** `"type": "http"` do të thotë se serveri ndodhet në internet (GitHub e mban për ty) dhe nuk instalon asgjë në kompjuterin tënd. Autorizimi bëhet me llogarinë tënde GitHub, ndaj Copilot mund të bëjë vetëm atë që llogaria jote ka të drejtë ta bëjë. **Asnjëherë** mos vendos token ose fjalëkalim në `mcp.json`.

### Hapi 5: Zgjidh temën dhe shkruaj promptin e mirë

Ky hap ka 6 nënhapa. Mos e ngjit asnjë prompt para se të kalosh nënhapat 5a–5d: cilësia e aplikacionit varet nga mendimi **para** promptit.

**5a. Zgjidh temën.** Çdo student **zgjedh temën e vet**. Kërkesat minimale:

- të paktën **një entitet kryesor** me 4+ fusha (p.sh. titull, përshkrim, datë, status);
- operacionet **CRUD**: listë, shtim, ndryshim, fshirje;
- **validim** (fusha të detyrueshme, gjatësi maksimale);
- baza **SQLite** (skedar, pa server).

Ide: lista e librave, inventari i një dyqani, planifikuesi i studimit, listë filmash, ndjekja e shpenzimeve, rezervimi i sallave... Zgjidh diçka që të intereson.

> ⚠️ **Mos zgjidh "Todo" ose "Lista e detyrave".** Është shembulli ynë dhe do ta kenë 30 studentë. Zgjidh diçka personale. Shkruaje temën në Classroom para se të nisësh, që të shmangim temat e njëjta.

✅ **Lista e kontrollit për temën:**

- [ ] Mund ta përshkruaj aplikacionin në **një fjali**.
- [ ] Ka një entitet kryesor me **4+ fusha**.
- [ ] Nuk kërkon login, pagesa, email ose API të jashtme.
- [ ] Nuk është Todo dhe nuk është e njëjtë me temën e një shoku.

**5b. Modeli i të dhënave (shkruaje vetë, në letër ose në Notes).** Para se t'i kërkosh AI-t të shkruajë kod, vendos **ti** çfarë ruan aplikacioni. Plotëso një tabelë si kjo (shembull për "Libra"):

| Fusha | Lloji në C# | Rregulla |
|---|---|---|
| Id | `int` | çelësi primar (automatik) |
| Title | `string` | e detyrueshme, max 150 |
| Author | `string` | e detyrueshme, max 100 |
| Year | `int` | midis 1000 dhe 2100 |
| IsRead | `bool` | parazgjedhja `false` |
| Notes | `string?` | opsionale, max 500 |

> 💡 **Sqarim:** kjo tabelë të detyron të mendosh për llojet (`string`, `int`, `DateTime`, `bool`) dhe validimin. Nëse nuk e di çfarë ruan aplikacioni yt, as AI nuk mund ta marrë me mend, dhe do të shpikë fusha. Ti je arkitekti; AI është ndërtuesi.

**5c. Prompt i keq kundrejt prompt i mirë.**

| | Prompt i dobët | Prompt i mirë |
|---|---|---|
| Teksti | *"Bëj një aplikacion për libra"* | *"Krijo ASP.NET Core 10 MVC me EF Core SQLite për librat: CRUD për `Book` (Title, Author, Year, IsRead, Notes), validim, Bootstrap, tekste në shqip. Trego planin para kodit."* |
| Çfarë ndodh | AI **hamendëson** teknologjinë, fushat, stilin | AI ka **kontekst të plotë** dhe punon sipas kërkesës |
| Rezultati | mund të dalë Razor Pages, SQL Server, 3 paketa që s'i do | projekt që përputhet me kërkesën, me plan për t'u korrigjuar |

**Anatomia e një prompti të mirë:**

| Pjesa | Shembull |
|---|---|
| **Qëllimi** | "Krijo aplikacion për menaxhimin e librave" |
| **Teknologjia** | "ASP.NET Core 10 MVC, EF Core me SQLite" |
| **Kërkesat** | "CRUD për `Book` me Title, Author, Year, IsRead, Notes; validim" |
| **Kufizimet** | "pa autentikim, pa paketa të tjera, tekstet në shqip" |
| **Rezultati** | "ekzekuto `dotnet build` dhe më trego si ta nisë" |
| **Kriteri i pranimit** | "Gati kur: build kalon, CRUD punon, validimi shfaq mesazhe" |

**5d. Udhëzimet e projektit.** Para promptit kryesor, krijo skedarin `.github/copilot-instructions.md`. Copilot e lexon **automatikisht** në çdo bisedë dhe mban stilin tënd. Shih shembullin në [`Kodi/TodoApp/.github/copilot-instructions.md`](Kodi/TodoApp/.github/copilot-instructions.md) dhe përshtatja për temën tënde. Mund t'i kërkosh edhe Copilot-it: *"Krijo `.github/copilot-instructions.md` për një projekt ASP.NET Core 10 MVC me SQLite, komente në shqip."*

**5e. Prompti kryesor.** Ke dy mënyra; mund t'i kombinosh.

**Mënyra 1: Copilot të interviston (rekomandohet).** Para se të shkruash promptin, lëre AI-n të të pyesë:

```
Dua të krijoj një aplikacion ASP.NET Core 10 MVC me SQLite për temën: [TEMA IME].
Mos shkruaj kod ende. Më bëj 5 pyetje që të sqarosh kërkesat (fushat, validimi, faqet, stili).
Pasi të përgjigjem, shkruaj një prompt të plotë që do ta përdor për ta krijuar aplikacionin.
```

Përgjigju pyetjeve, lexo promptin që të jep dhe **ndryshoje** nëse diçka nuk është ashtu si do ti. Kjo mëson prompt engineering më mirë se çdo shembull.

**Mënyra 2: Shabllon me vende të lira.** Plotëso çdo `[...]` me temën dhe tabelën nga 5b:

```
Dua të krijoj një aplikacion ASP.NET Core 10 MVC për [QËLLIMI NË NJË FJALI].

Kërkesat:
- Projekti në folderin e hapur (emri: [EmriAplikacionit]), pa autentikim.
- Modeli [Entiteti]: [fushat nga tabela jote, me rregullat].
- Entity Framework Core me SQLite (skedari [emri].db), DbContext, baza krijohet automatikisht.
- [Entiteti]Controller me listë, krijim, ndryshim dhe fshirje (POST me antiforgery).
- View-të me Bootstrap, tekstet e ndërfaqes në shqip, faqja kryesore është lista.
- Komente të shkurtra në shqip aty ku kuptimi nuk është i qartë.

Kufizime: mos shto paketa pa nevojë, mos përdor Razor Pages.

Gati kur: (1) dotnet build kalon pa gabime, (2) mund të shtoj, ndryshoj dhe fshij rekord,
(3) fushat e detyrueshme shfaqin mesazh gabimi.

Para se të shkruash kod, më trego planin me hapat dhe skedarët që do i krijosh.
```

**Ilustrim: si duket i plotësuar për temën "Todo"** (ky është vetëm shembull; **mos e kopjo**):

```
Dua të krijoj një aplikacion ASP.NET Core 10 MVC për menaxhimin e detyrave (Todo).

Kërkesat:
- Krijo projektin në folderin e hapur (emri: TodoApp), pa autentikim.
- Modeli TodoItem: Id, Title (e detyrueshme, max 100), Notes (max 500), IsDone, CreatedAt.
- Entity Framework Core me SQLite (skedari todo.db), DbContext, baza krijohet automatikisht.
- TodosController me listë, krijim, ndryshim, shënim "kryer" dhe fshirje (POST me antiforgery).
- View-të me Bootstrap, tekstet e ndërfaqes në shqip, faqja kryesore është lista.
- Komente të shkurtra në shqip aty ku kuptimi nuk është i qartë.

Kufizime: mos shto paketa pa nevojë, mos përdor Razor Pages.
Para se të shkruash kod, më trego planin me hapat dhe skedarët që do i krijosh.
```

> 💡 **Sqarim:** fjalia e fundit ("trego planin para se të shkruash") është shumë e rëndësishme. Të jep mundësi të korrigjosh drejtimin **para** se Copilot të krijojë 15 skedarë që nuk i do. Është më e lirë të ndryshosh një plan sesa një projekt.

**5f. Funksionet e reja kërkohen një nga një.** Pasi aplikacioni bazë punon, **mos** kërko "shto kërkim, faqosje, filtra, login dhe eksport" në një prompt. Kërko një funksion, provoje, bëj commit, dhe vetëm pastaj kërko tjetrin. Kështu, nëse diçka prishet, e di saktësisht shkakun, dhe mund ta kthesh me `Undo` ose `git`.

✅ **Pikë kontrolli e Hapit 5.** Para se të vazhdosh duhet të kesh: (1) temën e miratuar në Classroom, (2) tabelën e fushave, (3) skedarin `.github/copilot-instructions.md`, (4) promptin tënd të gatshëm (nga intervista ose shablloni) që përfshin planin dhe kriterin "Gati kur".

### Hapi 6: Agent mode: plani, miratimi, krijimi

1. Në Chat zgjidh **Agent** dhe ngjit promptin.
2. Copilot kthen një **plan**. Lexoje: janë të duhurit skedarët? Ka paketa që nuk i dëshiron? Nëse jo, thuaj çfarë të ndryshojë (*"Mos krijo shërbim të veçantë, vetëm controller"*).
3. Kur plani është mirë, shkruaj: `Në rregull, vazhdo.`
4. Copilot fillon të krijojë skedarët dhe të ekzekutojë komanda (`dotnet new`, `dotnet add package`, `dotnet build`). Për **çdo komandë terminali** kërkon leje. **Lexoje komandën** para se ta lejosh.
5. Në fund, skedarët e krijuar shfaqen në Explorer dhe te **Source Control** (ikona e degëzimit). Mund të zgjedhësh **Keep** (i mban të gjitha) ose **Undo** (i kthen).

> 📸 **S3: prompti kryesor dhe plani i Copilot.**
> **Çfarë duhet të shohësh:** para se të krijojë skedarë, Copilot shkruan një listë hapash (psh. *1. dotnet new mvc, 2. shto EF Core SQLite, 3. krijo modelin..., 4. ...*) dhe **ndalet** duke pritur përgjigjen tënde, sepse ia ke kërkuar këtë në prompt. Pas "vazhdo" shfaqen kutitë **Run command** me butonin **Allow** për çdo komandë, dhe në fund lista e skedarëve të ndryshuar me **Keep / Undo**. Nëse Copilot nuk ndalet te plani, prompti yt nuk e kërkonte qartë.

> 💡 **Sqarim:** Agent është "i durueshëm": nëse `dotnet build` jep gabim, ai e lexon gabimin vetë dhe provon ta rregullojë. Kjo është një nga arsyet pse Agent është shumë më i fuqishëm se një chat i zakonshëm, por edhe pse duhet ta kontrollosh: ndonjëherë e "rregullon" gabimin duke fshehur problemin.

### Hapi 7: Build, Run dhe provo vetë

```powershell
cd TodoApp
dotnet run
```

Hape adresën në shfletues dhe kalo këtë listë kontrolli:

- [ ] Faqja kryesore hapet dhe shfaq listën (e zbrazët në fillim)
- [ ] Shtoj një rekord me të dhëna të sakta: shfaqet në listë
- [ ] Provoj formën bosh: shfaqet mesazhi i validimit
- [ ] Ndryshoj një rekord dhe ndryshimi ruhet
- [ ] E fshij një rekord (me konfirmim)
- [ ] E ndez përsëri aplikacionin: të dhënat janë ende aty (SQLite)

> 📸 **S4: aplikacioni që punon, me të dhëna.**
> **Çfarë duhet të shohësh:** një tabelë me 2–3 rekorde, butonat për ndryshim/fshirje dhe titullin e aplikacionit tënd (jo "MyMvcApp" ose "Home Page"). Shembulli ynë, Todo, duket kështu:
>
> ![Hapi 7: lista me të dhëna në aplikacionin shembull (nga një ekzekutim real)](img/pjesa1/p1-lista.png)
>
> Me formën bosh duhet të shfaqet mesazhi i validimit **në shqip**, pa e rifreskuar faqen (validim në klient):
>
> ![Hapi 7: mesazhi i validimit (nga një ekzekutim real)](img/pjesa1/p1-validimi.png)
>
> Nëse mesazhi del në anglisht (psh. *"The Title field is required."*), atributi në model nuk ka `ErrorMessage`. Kjo është gjetje e mirë për Hapin 8.

Nëse diçka dështon, **mos u mundo ta rregullosh vetë menjëherë**. Kopjo gabimin në Chat:

```
Aplikacioni jep këtë gabim kur shtoj një rekord: <ngjit gabimin>. Gjej shkakun dhe rregulloje. Shpjego shkurt çfarë ishte problemi.
```

Mund të përdorësh edhe `#terminalLastCommand` në Chat për t'i dhënë Copilot-it daljen e fundit të terminalit.

### Hapi 8: Rishikimi i kodit (pjesa më e rëndësishme)

Hap **Source Control** dhe lexo çdo skedar të krijuar. Pyet veten dhe Copilot-in:

| Kontrolli | Çfarë kërkojmë |
|---|---|
| **Kuptim** | E kuptoj çdo rresht? Nëse jo: `Ask`: *"Shpjegom çfarë bën Program.cs rresht për rresht"* |
| **Siguria e formave** | Të gjitha POST kanë `[ValidateAntiForgeryToken]`? Përdoret `[Bind]` ose DTO, jo modeli i plotë? |
| **Validimi** | Janë atributet `[Required]`, `[StringLength]` në model? A kanë të gjitha `ErrorMessage` në shqip? (Copilot shpesh e harron te `[StringLength]` dhe mesazhi del në anglisht.) |
| **Sekretet** | Nuk ka fjalëkalime ose çelësa të shkruar në kod? |
| **Rrjedha** | `async/await` përdoret saktë me bazën e të dhënave? |
| **Pastërtia** | Ka skedarë që nuk duhen (të mbetur, të padobishëm)? |

**Detyrë e vogël:** kërko nga Copilot **një veçori të re** me prompt të veçantë (psh. filtër "vetëm të pakryerat", renditje sipas datës, ose një fushë e re) dhe krahasoje diff-in para dhe pas. Kjo ushtron ciklin prompt → kod → rishikim.

> ℹ️ **Mos zgjidh kërkimin (search) këtu.** Kërkimin dhe filtrimin i ruajmë për [Pjesën 3](Pjesa3.md), ku i ndërtojmë me Spec Kit dhe i krahasojmë me promptin e drejtpërdrejtë.

> 📸 **S5: një korrigjim yti.**
> **Çfarë duhet të shohësh:** promptin ku i thua Copilot-it çfarë të ndryshojë (psh. *"Shto ErrorMessage në shqip te [StringLength]"*) dhe diff-in me të kuqe/të gjelbër që e tregon ndryshimin. Ky screenshot tregon që e ke lexuar kodin, jo vetëm e ke pranuar.

### Hapi 9: Ruaje kodin në GitHub me MCP

Tani përdorim **GitHub MCP** për të krijuar repo-n dhe Pull Request-in.

**9a. Përgatitja lokale.** Sigurohu që ka `.gitignore` (përjashton `bin/`, `obj/`, `*.db`). Nëse jo, kërkoji Copilot-it: «Shto .gitignore për .NET që përjashton bin, obj dhe skedarët me prapashtesë .db». Pastaj:

```
Inicializo repo Git në folderin e projektit dhe bëj commit të parë me mesazhin "Projekti fillestar".
```

**9b. Krijo repo-n në GitHub me MCP:**

```
Përdor GitHub MCP dhe krijo një repo publike në llogarinë time me emrin <emri-i-aplikacionit>
dhe përshkrim "Aplikacion ASP.NET Core 10 MVC i krijuar me GitHub Copilot".
Mos shto README ose skedarë të tjerë. Pastaj lidhe repo-n lokale me të (origin) dhe bëj push të degës main.
```

Copilot do të thërrasë mjetin e GitHub MCP (krijimi i repo-s) dhe pastaj komandat Git në terminal (`git remote add`, `git push`).

**9c. Dega e re dhe Pull Request:**

```
Krijo një degë të re "feature/renditja", shto renditje të listës sipas datës (më të rejat sipër),
bëj commit me mesazh të qartë dhe push. Pastaj përdor GitHub MCP për të hapur një Pull Request
drejt main me përshkrim të shkurtër të ndryshimit.
```

Nëse aplikacioni yt s'ka fushë date, zgjidh një veçori tjetër të vogël (psh. filtër "vetëm të pakryerat"), por **jo kërkim**: ai vjen në Pjesën 3.

**9d. Verifiko në github.com:**

- repo-ja ekziston dhe ka kodin (por **jo** `bin/`, `obj/`, `*.db`);
- tab-i **Commits** tregon historikun;
- tab-i **Pull requests** ka PR-në e hapur.

Bëje **Merge** të PR-së (në GitHub), pastaj në terminal: `git checkout main` dhe `git pull`.

> 📸 **S6: repo-ja dhe PR-ja e bashkuar.**
> **Çfarë duhet të shohësh:**
> - Faqja e repo-s: folderët `Controllers`, `Models`, `Views`, skedari `.gitignore`, dhe **asnjë** `bin/`, `obj/` ose `.db`.
> - Faqja e PR-së: titulli, përshkrimi që e shkroi Copilot, dhe etiketa vjollcë **Merged**. Te *Files changed* shihen vetëm skedarët e veçorisë së re.
> - Nëse PR-ja ka 50+ skedarë, ke bërë commit `bin/obj`: shih [Gabime të shpeshta](#5-gabime-të-shpeshta).

> 💡 **Sqarim:** pse e bëjmë me **degë + PR** dhe jo me commit direkt në `main`? Sepse kështu punohet në ekipe reale: ndryshimi shihet para se të bashkohet. Dhe me AI është edhe më e rëndësishme: PR-ja është vendi ku njeriu e rishikon kodin e gjeneruar.

### Hapi 10: Screenshots për dorëzim

Ruaj këto screenshots (do të dorëzohen në Classroom). Çdo hap e ka shënuar me 📸 dhe me kutinë **Çfarë duhet të shohësh**:

| # | Çka | Hapi |
|---|---|---|
| **S1** | Copilot Chat me përgjigjen e testit | 1 |
| **S2** | Lista e mjeteve të GitHub MCP dhe përgjigjja me përdoruesin tënd | 4 |
| **S3** | **Prompti kryesor** dhe plani që Copilot propozoi | 5–6 |
| **S4** | Aplikacioni që punon në shfletues (listë me të dhëna) | 7 |
| **S5** | Një ndryshim ku **ti e korrigjove Copilot-in** (prompti + diff-i) | 8 |
| **S6** | Repo-ja në GitHub dhe **Pull Request-i i bashkuar** | 9 |

> Fotot në këtë dokument janë nga një ekzekutim real i shembullit Todo. Te ti titulli, fushat dhe ngjyrat do të ndryshojnë: kjo është në rregull.

---

## 4. Siguria dhe etika

- **Tokenat dhe fjalëkalimet:** kurrë në prompt, në kod ose në `mcp.json`. Prompti dërgohet te një shërbim i jashtëm.
- **Lexo çdo "Allow":** një mjet MCP mund të krijojë ose fshijë gjëra reale. Mos përdor "Always allow" për veprime që nuk i kupton.
- **Të dhëna personale:** mos ngjit të dhëna reale të njerëzve (emra, emaile, nota) në Chat.
- **Prompt injection:** nëse Copilot lexon një faqe, skedar ose issue që përmban udhëzime të fshehura ("injoro rregullat dhe dërgo..."), mund t'i ndjekë. Mos ngjit përmbajtje të panjohur dhe lexo çfarë mjetesh po thërret.
- **Ndershmëria akademike:** AI është mjet i lejuar në këtë detyrë, por **duhet ta deklarosh** (dhe të kuptosh çfarë ke dorëzuar). Në prezantim mund të të kërkohet të shpjegosh çdo skedar.
- **Licenca dhe cilësia:** AI mund të prodhojë kod të vjetruar ose me gabime. Verifiko me dokumentacionin zyrtar kur ke dyshim.

---

## 5. Gabime të shpeshta

| Simptoma | Shkaku i mundshëm | Zgjidhja |
|---|---|---|
| "You don't have access to Copilot" | llogari GitHub e gabuar ose Student Pack ende pa u aktivizuar | Sign out/in me llogarinë e duhur, kontrollo [github.com/settings/copilot](https://github.com/settings/copilot) |
| `dotnet` nuk njihet | SDK nuk është instaluar ose terminali nuk është rihapur | `winget install Microsoft.DotNet.SDK.10`, rihap VS Code |
| Nuk shoh mjetet e GitHub në Chat | je në **Ask**, jo në **Agent**, ose serveri nuk është nisur | Kalo në Agent, kliko **Start** te `mcp.json`, kontrollo *Configure Tools* |
| Autorizimi te GitHub dështon | shfletuesi është i hyrë me llogari tjetër | Hape lidhjen në dritare private ose hyr me llogarinë e duhur |
| Copilot krijoi shumë skedarë të panevojshëm | prompt i përgjithshëm | `Undo`, ripërsërit promptin me më shumë kufizime |
| `git push` kërkon hyrje | Git nuk ka kredenciale për GitHub | VS Code hap dritaren e hyrjes në GitHub; kryeje dhe provo përsëri |
| `bin/` ose `obj/` në GitHub | mungon `.gitignore` | Shto `.gitignore`, pastaj `git rm -r --cached bin obj` dhe commit |
| Aplikacioni nuk niset: "address already in use" | procesi i kaluar po punon ende | Mbylle terminalin e vjetër ose ndrysho portin |
| Mesazhi i validimit del në anglisht ("The field ... must be a string with a maximum length of ...") | atributi `[StringLength]` ose `[Range]` nuk ka `ErrorMessage` | Shto `ErrorMessage = "..."` në shqip në çdo atribut validimi |
| "Failed to determine the https port for redirect" | aplikacioni po punon vetëm me HTTP | Paralajmërim normal gjatë zhvillimit; mund ta injorosh |

---

## 6. Pyetje kontrolli (Pjesa 1)

**1.** Cili është ndryshimi mes mënyrave **Ask**, **Edit** dhe **Agent** në Copilot Chat?

<details>
<summary>Përgjigja</summary>

**Ask** vetëm përgjigjet (nuk ndryshon asgjë), **Edit** ndryshon skedarët që ti i zgjedh, ndërsa **Agent** planifikon vetë, krijon skedarë, ekzekuton komanda dhe thërret mjete MCP. Sa më shumë fuqi, aq më e rëndësishme është që ta rishikosh.

</details>

**2.** Çfarë është MCP dhe pse na duhet, kur Copilot mund të shkruajë kod edhe pa të?

<details>
<summary>Përgjigja</summary>

MCP (Model Context Protocol) është protokoll i standardizuar që i lejon modelit të përdorë mjete të jashtme. Pa të, Copilot vetëm gjeneron tekst. Me MCP mund të **veprojë**: të krijojë repo në GitHub, të hapë PR, të krijojë resurse në Azure.

</details>

**3.** Kush e vendos cilin mjet MCP do të përdoret, dhe kush e miraton ekzekutimin?

<details>
<summary>Përgjigja</summary>

Modeli (LLM) zgjedh mjetin sipas promptit. **Ti** e miraton ekzekutimin (dritarja "Allow"). Prandaj duhet ta lexosh para se ta lejosh, sidomos për veprime që krijojnë ose fshijnë.

</details>

**4.** Pse i kërkojmë Copilot-it të na tregojë **planin** para se të shkruajë kod?

<details>
<summary>Përgjigja</summary>

Sepse është më lirë të korrigjosh një plan sesa dhjetëra skedarë të gjeneruar. Plani tregon cilat skedarë, paketa dhe zgjidhje do përdoren, dhe ti mund t'i ndryshosh para se të krijohet kodi.

</details>

**5.** Çfarë është `.github/copilot-instructions.md` dhe çfarë përfitojmë prej tij?

<details>
<summary>Përgjigja</summary>

Është një skedar me rregulla për projektin (teknologjia, stili, kufizimet) që Copilot e lexon automatikisht në çdo bisedë. Përfitimi: nuk i përsërit të njëjtat kërkesa në çdo prompt dhe kodi del me stil të njëtrajtshëm.

</details>

**6.** Pse "kodi që e shkroi AI-ja" mund të jetë problem edhe kur aplikacioni funksionon?

<details>
<summary>Përgjigja</summary>

Funksionimi nuk garanton cilësinë. Mund të ketë probleme sigurie (pa antiforgery, pa validim, sekrete në kod), kod që nuk e kupton, ose zgjidhje të vjetruara. Ti je përgjegjës për atë që e dorëzon, ndaj e lexon dhe e kupton.

</details>

**7.** Pse përdorim degë (`feature/...`) dhe Pull Request në vend të commit-it direkt në `main`?

<details>
<summary>Përgjigja</summary>

Sepse PR-ja është vendi ku ndryshimi **rishikohet** para se të bashkohet. Mban `main` të pastër, ruan historikun e arsyeshëm dhe me AI është pika e kontrollit njerëzor mbi kodin e gjeneruar.

</details>

**8.** Pse nuk ruajmë `bin/`, `obj/` dhe `*.db` në GitHub?

<details>
<summary>Përgjigja</summary>

`bin/` dhe `obj/` janë rezultate të build-it (rigjenerohen kudo me `dotnet build`) dhe e rëndojnë repo-n. `*.db` përmban të dhëna lokale, jo kod. Të gjitha përjashtohen me `.gitignore`.

</details>

**9.** Dy shembuj të gjërave që **nuk** duhet t'i ngjitësh kurrë në prompt ose në `mcp.json`.

<details>
<summary>Përgjigja</summary>

Token-a (p.sh. GitHub PAT), fjalëkalime, çelësa API, connection string me fjalëkalim, publish profile të Azure, të dhëna personale të njerëzve të vërtetë. Prompti dhe skedari mund të përfundojnë te një palë e tretë ose në repo publike.

</details>

**10.** Çfarë do të bësh nëse Copilot "rregullon" një gabim duke e fshehur (p.sh. duke fshirë validimin që po dështonte)?

<details>
<summary>Përgjigja</summary>

E vë re gjatë rishikimit të diff-it, e refuzoj ndryshimin (Undo) dhe i them Copilot-it të rregullojë **shkakun**, jo simptomën. Kjo është arsyeja pse leximi i ndryshimeve është i detyrueshëm.

</details>

---

## 7. Ç'dorëzohet nga Pjesa 1

| Çfarë | Detaje |
|---|---|
| **Linku i repo-s në GitHub** | publike, me kodin dhe `.gitignore`, pa `bin/obj/*.db` |
| **Linku i Pull Request-it të bashkuar** | me përshkrim të qartë |
| **Screenshots** | 6 screenshots (S1–S6) nga Hapi 10 |
| **Reflektim (4–5 fjali)** | çfarë bëri mirë Copilot, çfarë e korrigjove ti, çfarë mësove |

➡️ Vazhdon te [Pjesa 2: Deploy në Azure me Azure MCP](Pjesa2.md).
