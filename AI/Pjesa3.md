# Pjesa 3: Spec-Driven Development (SDD) me GitHub Spec Kit

> **Kohëzgjatja:** rreth 2–2.5 orë · **Parakushte:** Pjesët 1 dhe 2 të kryera (aplikacion MVC në GitHub dhe në Azure)

## Përmbajtja

0. [Hyrje: pse specifikim para kodit?](#0-hyrje-pse-specifikim-para-kodit)
1. [Hapat](#1-hapat)
2. [Siguria dhe cilësia](#2-siguria-dhe-cilësia)
3. [Gabime të shpeshta](#3-gabime-të-shpeshta)
4. [Pyetje kontrolli](#4-pyetje-kontrolli-pjesa-3)
5. [Dorëzimi përfundimtar](#5-dorëzimi-përfundimtar)

---

## 0. Hyrje: pse specifikim para kodit?

Në Pjesën 1 punuam me **prompte**: i thoshim AI-t çfarë duam dhe ai shkruante kodin. Kjo funksionon shumë mirë për aplikacione të vogla. Kur funksioni bëhet më i madh (p.sh. **login me role**), një prompt i vetëm nuk mjafton: AI hamendëson shumë gjëra, kërkesat humbasin në bisedë dhe nesër nuk mbahet mend pse u vendos ashtu.

**Spec-Driven Development (SDD)** e kthen rendin: **fillimisht shkruhet specifikimi** (çfarë dhe pse), pastaj plani (si), pastaj detyrat, dhe vetëm në fund kodi. Çdo hap ruhet si skedar `.md` në repo.

![Rrjedha SDD](img/sdd-rrjedha.svg)

| | Prompt i drejtpërdrejtë ("vibe") | Spec-Driven |
|---|---|---|
| Pika e nisjes | një prompt | një specifikim i shkruar |
| Kush vendos detajet? | AI (hamendëson) | ti (në spec), AI të pyet për paqartësitë |
| Ku ruhen kërkesat? | në bisedë (humbet) | në `spec.md` (në Git) |
| Verifikimi | "duket mirë" | kriteret e pranimit në spec |
| Më i mirë për | prototipe të vogla | funksione të mëdha, punë në grup |

**Spec Kit** është mjeti i hapur i GitHub që e ndjek këtë proces me komanda brenda Copilot Chat. Është mjet i ri dhe komandat mund të ndryshojnë; nëse diçka nuk përputhet me këtë tekst, shikoni [dokumentacionin](https://github.github.io/spec-kit/).

**Çfarë do të bëjmë:**

1. e provojmë një funksion të vogël (kërkim dhe filtrim) **me prompt të drejtpërdrejtë**;
2. e instalojmë Spec Kit në aplikacionin tuaj;
3. e ndërtojmë funksionin e madh, **login me ASP.NET Core Identity**, me SDD, me **teste xUnit**;
4. e provojmë të njëjtin funksion të kërkimit **me spec** dhe i krahasojmë;
5. vendosim **GitHub Actions** që e deplojon në Azure automatikisht.

---

## 1. Hapat

### Hapi 1: Instalo mjetet

Spec Kit ka nevojë për **Python 3.11+** dhe **uv** (menaxher paketash për Python).

```powershell
winget install Python.Python.3.12
winget install astral-sh.uv
```

Mbylle dhe hape terminalin, pastaj:

```powershell
python --version
uv --version
uv tool install specify-cli
specify --help
```

Nëse `specify` nuk njihet, ekzekuto `uv tool update-shell`, rihap terminalin dhe provo sërish.

**Kontrolli:** `specify --help` shfaq listën e komandave.

> 📸 **S1: terminali me `uv --version` dhe `specify --help`.**
> **Çfarë duhet të shohësh:** versionin e `uv`, versionin e `specify`, pastaj titullin *GitHub Spec Kit - Spec-Driven Development Toolkit* dhe kutinë **Commands** me `init`, `check`, `version`, `integration`, `workflow` etj. Nëse del "command not found", mbyll e hap terminalin ose ekzekuto `uv tool update-shell`.
>
> ![S1: specify --help](img/pjesa3/p3-s1-specify-help.png)
>
> *Dalje reale nga prova me Spec Kit 0.16.2 (versioni yt mund të jetë më i ri).*

### Hapi 2: Pika e nisjes: aplikacioni nga Pjesa 1

1. Hap folderin e aplikacionit tënd nga Pjesa 1 (ai që është në GitHub dhe në Azure).
2. Sigurohu që `main` është i pastër dhe i përditësuar: `git status` pa ndryshime, `git pull`.
3. Kontrollo që punon: `dotnet build` dhe `dotnet run`.

> 💡 **Sqarim:** SDD nuk kërkon që të nisësh nga zero. Spec Kit mund të shtohet në një projekt ekzistues dhe të përdoret për **një ndryshim të kufizuar** (një funksion). Kjo është saktësisht ajo që po bëjmë.

### Hapi 3: Krahasimi A: funksioni i vogël me prompt të drejtpërdrejtë

Para se të provojmë SDD, duam një pikë krahasimi.

1. Krijo degë: `git checkout -b vibe/kerkim`
2. Hap Copilot Chat në **Agent** dhe shkruaj një prompt të shkurtër, si në Pjesën 1:

   ```
   Shto kërkim dhe filtrim në faqen kryesore të listës: kërkim sipas tekstit në fushat kryesore dhe një filtër sipas statusit ose kategorisë.
   ```

3. Lëre të punojë, pastaj `dotnet build` dhe provoje në shfletues.
4. **Mbaj shënime** (do t'i përdorësh në Hapin 11):
   - sa pyetje bëri Copilot para se të shkruante? (zakonisht asnjë)
   - sa skedarë ndryshoi?
   - çfarë supozoi pa të pyetur? (p.sh. kërkim në cilat fusha, a ndan shkronjat e mëdha/të vogla)
   - çfarë nuk punon ose nuk e deshe?
5. Bëj commit në degën `vibe/kerkim`, **mos e bashko** në `main`, dhe kthehu: `git checkout main`.

> 📸 **S2: prompti i drejtpërdrejtë dhe përgjigjja e Copilot.** 📸 **S3: faqja me kërkim/filtrim në shfletues.**
> **Çfarë duhet të shohësh:** zakonisht Copilot **nis menjëherë** të shkruajë kod, pa pyetur gjë, dhe merr vendime vetë (kërkim në titull apo edhe në përshkrim? me filtër apo pa?). Në shfletues shfaqet një kuti kërkimi që punon, por me supozime që ti nuk i ke kërkuar. Numëro sa pyetje bëri: shpesh zero.

### Hapi 4: Inicializo Spec Kit në projekt

1. Krijo degë të re: `git checkout -b feature/spec-kit`
2. Në rrënjën e repo-s:

   ```powershell
   specify init --here --force --integration copilot --script ps
   ```

   `--here` do të thotë "në folderin aktual", `--force` lejon një folder jo bosh, `--script ps` zgjedh skriptet PowerShell për Windows (pa të, të pyet në terminal). Nuk fshin kodin tënd dhe nuk e prek `copilot-instructions.md` ekzistues.

   ![specify init: dalja reale](img/pjesa3/p3-s4a-specify-init.png)

   *Dalje reale nga prova mbi TodoApp. Kutia **Agent Folder Security** është paralajmërim i përgjithshëm: skills që shton Spec Kit te `.github/` mund të bëhen commit, por mos ruaj **kurrë** token ose fjalëkalime në `.github/`.*
3. Shiko `git status`: ka shtuar folderin `.specify/` (shabllonet, skriptet, `memory/constitution.md`) dhe **10 skills** për Copilot te `.github/skills/speckit-*`. **Lexoji** se çfarë u shtua.
4. Bëj commit: `git add -A` dhe `git commit -m "Shto Spec Kit"`.
5. Rihap Copilot Chat (ose rinis VS Code) që të shfaqen komandat e reja.

**Kontrolli:** në Chat, shkruaj `/speckit` dhe duhet të shfaqen komandat `speckit-constitution`, `speckit-specify`, `speckit-plan`...

> 📸 **S4: `git status` pas `specify init`.** 📸 **S5: Chat me komandat `/speckit...`.**
> **Çfarë duhet të shohësh:** `git status` liston si të reja (`??`) skedarët `.github/skills/speckit-*/SKILL.md` dhe `.specify/...`, si në foton më poshtë. Në Chat, kur shkruan `/speckit`, del lista: `constitution`, `specify`, `clarify`, `plan`, `tasks`, `analyze`, `checklist`, `implement`, `converge`, `taskstoissues`.
>
> ![S4: git status pas specify init](img/pjesa3/p3-s4b-git-status.png)
>
> ![S5: komandat /speckit në Chat](img/pjesa3/p3-s5-commands.png)
>
> *S5 nga një provë reale (Spec Kit 0.16.2): 10 komandat shfaqen kur shkruan `/speckit`. Rezultati yt mund të ndryshojë sipas versionit.*

> 💡 **Sqarim:** komandat `/speckit-...` shkruhen **në Chat të Copilot** (jo në terminal). Në disa versione shkruhen me pikë (`/speckit.specify`). Përdor atë që të sugjeron Chat-i.

### Hapi 5: Constitution (rregullat e projektit)

**Constitution** është një skedar me parimet që AI duhet t'i respektojë gjatë gjithë projektit. Krijohet një herë. Përdor vetëm parime që janë **të vërteta ose që i miraton ti**, jo gjëra të shpikura.

```
/speckit-constitution Ky projekt është aplikacion ASP.NET Core 10 MVC me SQLite.
Parime: kodi i qartë me komente në shqip aty ku duhet; çdo funksion i ri ka teste xUnit;
asnjë sekret (fjalëkalim, çelës) nuk shkruhet në kod ose në repo;
validimi bëhet edhe në server; ndryshimet bëhen me degë dhe Pull Request, jo direkt në main.
```

Lexo skedarin e krijuar (`.specify/memory/constitution.md`). Nëse diçka nuk të pëlqen, ndryshoje ose kërkoji Copilot-it ta rregullojë.

Para komandës, skedari është vetëm **shabllon** me vende bosh në kllapa (`[PROJECT_NAME]`, `[PRINCIPLE_1_NAME]`...):

![constitution.md para komandës: shabllon](img/pjesa3/p3-s6a-constitution-template.png)

> 📸 **S6: prompti i `constitution` dhe `constitution.md` i hapur.**
> **Çfarë duhet të shohësh:** të gjitha `[...]` janë zëvendësuar me parimet e tua, me tituj (p.sh. *I. Testet*, *II. Asnjë sekret në kod*) dhe fjalët "MUST / duhet". Lart ka një koment *Sync Impact Report*, poshtë **Version** dhe **Ratified** (data). Nëse mbetet ndonjë `[...]` ose ka vetëm fjali të përgjithshme si "kod i mirë", kërkoji Copilot-it ta plotësojë dhe ta bëjë më konkret.
>
> ![S6: constitution.md pas komandës](img/pjesa3/p3-s6-constitution.png)
>
> *Nga një provë reale mbi TodoApp; teksti yt do të jetë ndryshe, por struktura e njëjtë.*

### Hapi 6: Specify (çfarë dhe pse, pa teknologji)

Funksioni i madh: **login dhe role**. Shkruaj vetëm **çfarë** duhet të bëjë dhe **pse**; teknologjinë e lëmë për planin.

```
/speckit-specify Shto autentikim në aplikacion. Vizitorët e paregjistruar mund vetëm
të shohin listën. Përdoruesit e regjistruar mund të krijojnë, ndryshojnë dhe fshijnë
rekordet e tyre. Një administrator mund të ndryshojë dhe fshijë rekordet e të gjithëve.
Përdoruesi mund të regjistrohet, të hyjë dhe të dalë. Çdo rekord i ri ruan kush e ka krijuar.
Aplikacioni duhet të ketë një administrator fillestar, por pa fjalëkalim të shkruar në kod.
```

(Përshtate me temën tënde: "rekord" bëje "libër", "film" etj.)

Copilot krijon një folder nën `specs/` (p.sh. `specs/001-autentikimi/`) me `spec.md` dhe `checklists/requirements.md`. Degë të re krijon vetëm nëse ke shtuar extension-in `git`; përndryshe vazhdon në degën `feature/spec-kit`. **Lexoje me kujdes:**

- historitë e përdoruesit (User Stories) dhe kriteret e pranimit;
- kërkesat funksionale;
- rastet kufitare (p.sh. çfarë ndodh nëse përdoruesi fsheh/shfaq vetëm rekordet e tij).

> 📸 **S7: prompti i `specify`.** 📸 **S8: `spec.md` i hapur.**
> **Çfarë duhet të shohësh:** folderin `specs/001-.../` me `spec.md`. Brenda: **User Scenarios** (historitë e përdoruesit me prioritet P1, P2...), për secilën **Acceptance Scenarios** (Given / When / Then), **Edge Cases**, **Functional Requirements** (FR-001...) dhe **Success Criteria**. Nëse diçka është shumë e paqartë, Copilot shënon deri në 3 `[NEEDS CLARIFICATION]` dhe mund të të pyesë menjëherë me një tabelë opsionesh. Spec-i flet për **çfarë**, jo për teknologji.
>
> ![S7: prompti i specify dhe përgjigjja](img/pjesa3/p3-s7-specify.png)
>
> ![S8: spec.md i hapur](img/pjesa3/p3-s8-spec.png)
>
> *Nga një provë reale; rezultati yt do të ndryshojë.*

> 💡 **Sqarim:** nëse në spec shfaqet teknologji ("përdor JWT", "tabela Users"), ajo është e hershme. Spec-i duhet të flasë me gjuhën e **përdoruesit**, jo të programuesit. Kërkoji Copilot-it: *"Hiq detajet teknike nga spec, ato shkojnë te plani."*

### Hapi 7: Clarify (AI të pyet)

```
/speckit-clarify
```

Copilot të bën deri në **5 pyetje** për gjërat e paqarta (p.sh. "A mund të shohin vizitorët edhe emrin e krijuesit?", "Çfarë ndodh kur fshihet një përdorues?"). Përgjigju me mendim, jo me "çfarëdo". Përgjigjet futen në `spec.md`.

Nëse ke mbetur me paqartësi, ekzekuto sërish `/speckit-clarify`.

> 📸 **S9: pyetjet e `clarify` dhe përgjigjet e tua.** 📸 **S10: pjesa e `spec.md` ku u shtua përgjigja.**
> **Çfarë duhet të shohësh:** Copilot të bën **një nga një** pyetje (gjithsej deri në 5), shpesh me opsione A/B/C dhe një opsion të rekomanduar; ti zgjedh ose shkruan përgjigje të shkurtër. Pastaj në `spec.md` shfaqet seksioni `## Clarifications` → `### Session 2026-...` me një rresht *Q: ... → A: ...* për çdo përgjigje, dhe pjesët përkatëse të spec-it përditësohen.
>
> ![S9: përmbledhja e clarify](img/pjesa3/p3-s9-clarify.png)
>
> *Në provën reale, Copilot bëri 5 pyetje (lista, fjalëkalimi, bllokimi pas hyrjeve të dështuara, kohëzgjatja e seancës, fshirja) dhe në fund dha këtë tabelë me ku u zbatua secila përgjigje. Te secila pyetje u pranua opsioni i rekomanduar ("yes").*
>
> ![S10: seksioni Clarifications te spec.md](img/pjesa3/p3-s10-clarifications.png)

✅ **Kontroll:** përpara se të planifikosh, lexo `spec.md` si klient: kjo është ajo që dua? Nëse jo, ndryshoje **tani**; është më e lirë se pas kodimit.

### Hapi 8: Plan (si e ndërtojmë)

Këtu futet teknologjia:

```
/speckit-plan Përdor ASP.NET Core Identity me cookie authentication dhe EF Core me SQLite
(të njëjtën bazë ekzistuese). Rolet: Admin dhe User. Krijo administratorin fillestar
nga konfigurimi (user-secrets lokalisht, App Settings në Azure). Teste xUnit për
logjikën e autorizimit. Mos ndrysho strukturën ekzistuese pa nevojë.
```

Copilot krijon `plan.md` dhe skedarë ndihmës në të njëjtin folder: `research.md` (vendimet), `data-model.md` (entitetet), `quickstart.md` (si provohet) dhe ndonjëherë `contracts/`. Kontrollo:

- përdor teknologjinë që kërkove (jo diçka tjetër)?
- bën migrimin e bazës ekzistuese pa humbur të dhëna?
- ku do të vendosen testet?
- **ku ruhet fjalëkalimi i administratorit?** (duhet jashtë kodit!)

> 📸 **S11: prompti i `plan` dhe `plan.md`.** 📸 **S12: seksioni për administratorin fillestar.**
> **Çfarë duhet të shohësh:** `plan.md` me teknologjinë (ASP.NET Core MVC, Identity, SQLite, xUnit), strukturën e folderëve, modelin e të dhënave dhe vendimet. Te administratori fillestar duhet të shkruhet që kredencialet vijnë nga **user-secrets lokalisht** dhe **App Settings në Azure**, **jo** nga kodi. Nëse sheh fjalëkalim të shkruar, kërkoje ta ndryshojë.
>
> ![S11: prompti i plan](img/pjesa3/p3-s11a-plan-prompt.png)
>
> ![S11: plan.md](img/pjesa3/p3-s11b-plan.png)
>
> ![S12: administratori fillestar te research.md dhe përmbledhja e planit](img/pjesa3/p3-s12-admin.png)
>
> *Nga një provë reale. Vëre te S12: `AdminSeeder` lexon `InitialAdmin:Email` dhe `InitialAdmin:Password` nga user-secrets / App Settings, asgjë te `appsettings*.json`. Vëre edhe paralajmërimin në fund: `todo.db` lokale duhet fshirë një herë (shih Hapin 9).*

### Hapi 9: Tasks dhe Analyze

```
/speckit-tasks
```

Krijohet `tasks.md`: një listë e renditur me detyra të vogla (modeli, migrimi, regjistrimi, hyrja, rolet, testet...). Çdo detyrë duhet të jetë e vogël dhe e verifikueshme.

Pastaj kërko kontrollin e konsistencës:

```
/speckit-analyze
```

Kjo krahason spec, plan dhe tasks dhe gjen mospërputhje (p.sh. një kërkesë pa detyrë). Rregullo ato që gjen, para se të vazhdosh.

> 📸 **S13: `tasks.md`.** 📸 **S14: raporti i `analyze`.**
> **Çfarë duhet të shohësh:** `tasks.md` është listë me kuti, në formatin `- [ ] T012 [P] [US1] Përshkrimi në rrugë/skedar.cs`: `T012` numri, `[P]` = mund të bëhet paralelisht, `[US1]` = historia e përdoruesit. Detyrat janë të grupuara sipas fazave (Setup, Foundational, User Story 1, 2...). `analyze` jep raport me tabelë gjetjesh sipas rëndësisë (CRITICAL, HIGH, MEDIUM, LOW), p.sh. "kërkesë pa detyrë", ose thotë që nuk ka probleme. Nuk ndryshon asnjë skedar.
>
> ![S13: tasks.md](img/pjesa3/p3-s13-tasks.png)
>
> ![S14: raporti i analyze](img/pjesa3/p3-s14a-analyze.png)
>
> *Nga një provë reale. `analyze` gjeti 2 probleme HIGH dhe disa MEDIUM, p.sh. **I1**: spec-i thoshte që rekordet ekzistuese mbeten, por plani fshinte `todo.db`; **U3**: cookie me `Secure=Always` nuk punon mbi `http` lokalisht, kështu hyrja do të dështonte pa u kuptuar pse. Këto janë gabime që do t'i gjeje vetëm pas kodimit.*

`analyze` vetë nuk ndryshon asgjë. Për t'i rregulluar, përgjigju në Chat, p.sh. *"Po. Apliko ndryshimet për C1, I1, U2, U3 dhe E1"*. Copilot përditëson spec, plan dhe tasks, dhe mund të shtojë detyra të reja:

![S14: ndryshimet pas analyze](img/pjesa3/p3-s14b-analyze-fix.png)

*Nga një provë reale; gjetjet e tua do të jenë të tjera.*

### Hapi 10: Implement dhe Converge

```
/speckit-implement
```

Copilot ekzekuton detyrat një nga një (shkruan kod, teste, ekzekuton `dotnet build` dhe `dotnet test`). **Lexo çdo komandë** para se ta lejosh, si më parë.

Kur mbaron:

1. `dotnet build` dhe `dotnet test`: duhet të kalojnë.
2. Nise aplikacionin dhe provo vetë: regjistrim, hyrje, dalje; një përdorues i thjeshtë nuk mund të fshijë rekordin e tjetrit; administratori mundet.
3. Kontrollo që fjalëkalimi i administratorit **nuk gjendet** në asnjë skedar (`git grep -i password`).
4. Kërko vlerësimin e rezultatit ndaj spec-it:

   ```
   /speckit-converge
   ```

   Nëse shton detyra të reja, ekzekuto `/speckit-implement` dhe `/speckit-converge` përsëri, deri sa të raportojë **Converged**.

> 📸 **S15: Chat gjatë `implement` me dritaren e lejes.** 📸 **S16: `dotnet test`.** 📸 **S17: hyrja/regjistrimi.** 📸 **S18: përdorues i thjeshtë i refuzuar.** 📸 **S19: pamja si Admin.** 📸 **S20: `converge`.**
> **Çfarë duhet të shohësh:**
> - **S15:** Copilot kryen detyrat një nga një, i shënon `[x]` te `tasks.md` dhe kërkon leje për komanda (`dotnet add package`, `dotnet test`). Lexoji para se t'i lejosh.
> - **S16:** `Passed!  - Failed: 0, Passed: N, Skipped: 0`.
> - **S17:** faqet *Register* dhe *Login* të ASP.NET Identity; pas hyrjes shfaqet emri/emaili lart djathtas dhe *Logout*.
> - **S18:** kur përdoruesi A hap/fshin rekordin e përdoruesit B, merr *Access denied* (403) ose faqe "nuk u gjet", jo rekordin.
> - **S19:** Admini i sheh të gjitha rekordet dhe mund t'i menaxhojë.
> - **S20:** nëse gjithçka përputhet: **"✅ Converged — the implementation satisfies the spec, plan, and tasks."** Nëse jo, shton detyra të reja në fund të `tasks.md` dhe të rekomandon `/speckit-implement` sërish.
>
> *Fotot më poshtë janë nga një provë reale mbi TodoApp. Rezultati yt do të ndryshojë (numri i detyrave, testeve dhe gjetjeve).*
>
> ![S15: implement gjatë punës](img/pjesa3/p3-s15a-implement-run.png)
>
> ![S15: implement përfundoi](img/pjesa3/p3-s15b-implement-done.png)
>
> *Në provë, Chat ishte me leje "Allow all", prandaj nuk shihet dritarja e lejes. Ti lexoji komandat para se t'i lejosh. `implement` nuk bën commit as PR; këtë e bën ti (Hapi 13).*
>
> ![S16: dotnet test](img/pjesa3/p3-s16-test.png)
>
> *Projekti nuk ka `.sln`, prandaj `dotnet test` në rrënjë nuk gjen teste. Ekzekuto `dotnet test tests\TodoApp.Tests`.*
>
> ![S17: regjistrimi me fjalëkalim të shkurtër](img/pjesa3/p3-s17a-register-error.png)
>
> *Gjetje e vërtetë: mesazhi për fjalëkalimin është shqip, por "The ConfirmPassword field is required" mbeti anglisht. Kjo është pikërisht gjë që e kap testimi me dorë.*
>
> ![S17: përdoruesja ana pas hyrjes](img/pjesa3/p3-s17b-login.png)
>
> ![S18: ben merr 403](img/pjesa3/p3-s18-forbidden.png)
>
> ![S19: admini sheh butonat te rekordi i Anës](img/pjesa3/p3-s19-admin.png)
>
> **Converge është cikël.** Në provë u deshën **3 raunde**:
>
> ![S20: converge raundi 1, 5 gjetje](img/pjesa3/p3-s20a-converge-r1.png)
>
> *Raundi 1: 5 gjetje (p.sh. kërkesa pa test), u shtuan detyrat T032–T036 → `/speckit-implement`.*
>
> ![S20: converge raundi 2, 2 gjetje](img/pjesa3/p3-s20b-converge-r2.png)
>
> *Raundi 2: 2 gjetje (mungonin testet për Logout dhe për `HomeController.Status`), u shtuan T037–T038 → `/speckit-implement` sërish.*
>
> ![S20: Converged](img/pjesa3/p3-s20c-converged.png)
>
> *Raundi 3: **Converged**, 0 gjetje, 35 teste të gjelbra (nga 26 pas raundit të parë). Dy detyra mbetën qëllimisht të hapura (commit/PR dhe deploy), sepse i bën njeriu.*

> 💡 **Sqarim:** `converge` e pyet vetes "a e bën kodi çfarë thotë spec-i?". Nëse jo, ose rregullohet kodi, ose ndryshohet spec-i, por **asnjëherë** nuk lihet mospërputhja pa u vënë re.

### Hapi 11: Krahasimi B: funksioni i vogël me spec

Tani e njëjta gjë si në Hapin 3 (kërkim dhe filtrim), por me SDD, në një degë të re nga `main` (pasi të bashkohet login-i) ose nga `feature/spec-kit`:

```
/speckit-specify Shto kërkim dhe filtrim në faqen kryesore të listës...
```

Kalo përmes `clarify`, `plan`, `tasks`, `implement`. **Krahaso** me shënimet e Hapit 3:

| | A: Prompt i drejtpërdrejtë | B: Spec-Driven |
|---|---|---|
| Sa pyetje bëri AI? | | |
| Sa kohë more (përafërsisht)? | | |
| Çfarë supozoi AI pa pyetur? | | |
| A ka teste? | | |
| A përputhet me atë që doja? | | |
| Çfarë të pëlqeu më shumë? | | |

Plotëso këtë tabelë, do të të duhet në reflektim. Nuk ka përgjigje "e saktë": për një funksion kaq të vogël, prompti mund të jetë më i shpejtë. Pyetja është **kur** ia vlen SDD.

> 📸 **S21: tabela A/B e plotësuar.** 📸 **S22: `spec.md` i funksionit të kërkimit.**
> **Çfarë duhet të shohësh:** tabela me përgjigje të tua konkrete (numra pyetjesh, minuta, supozime). Zakonisht B bën më shumë pyetje dhe merr më shumë kohë, por ka teste dhe më pak surpriza. `spec.md` i kërkimit ka kritere të qarta (çfarë kërkohet, çfarë ndodh pa rezultat), ndryshe nga prompti i shkurtër i Hapit 3.

### Hapi 12: CI/CD me GitHub Actions

Deri tani deploy-n e bëmë me dorë, nga Copilot. Në praktikë, çdo bashkim në `main` deplojohet **automatikisht**.

Kërkoji Copilot-it (Agent):

```
Krijo një workflow GitHub Actions (.github/workflows/deploy.yml) që, në çdo push në main:
1) bën restore, build dhe dotnet test;
2) bën dotnet publish -c Release;
3) e deploj te Web App ekzistues në Azure.
Mos shkruaj asnjë sekret në skedar. Më trego si ta konfiguroj autentikimin dhe cilat sekrete duhen te GitHub (Settings -> Secrets and variables -> Actions).
```

Autentikimi në Azure ka dy rrugë:

- **OIDC** (rekomandohet): pa fjalëkalime; Azure i beson workflow-it të repo-s tënde. Mund ta konfigurosh me `azd pipeline config`. Në llogari studenti ndonjëherë dështon për shkak të lejeve në Entra ID.
- **Publish profile** si **GitHub Secret** (rruga e thjeshtë): shkarkon publish profile nga portali Azure (Web App → *Get publish profile*), e ngjit te **Secrets** si `AZURE_WEBAPP_PUBLISH_PROFILE`. **Kurrë** mos e vendos në repo ose në prompt. Në disa Web App duhet aktivizuar autentikimi bazë (*SCM basic auth*) te Configuration → General settings.

Pastaj:

1. Bëj PR me workflow-n dhe bashkoje.
2. Te **Actions** në GitHub shiko ekzekutimin: të gjitha hapat të jenë të gjelbër.
3. Bëj një ndryshim të vogël (p.sh. një tekst), PR, bashkoje; pas 2–3 minutash ndryshimi duhet të jetë live pa e bërë ti deploy-n.

> 🔁 **Alternativa pa Azure (vetëm CI).** Nëse s'ke më kredit Azure, Web App-i është fshirë, ose autentikimi (OIDC/publish profile) nuk punon në llogarinë tënde, bëj vetëm **CI**: workflow që teston çdo PR, pa deploy. Kërkoji Copilot-it:
>
> ```
> Krijo një workflow GitHub Actions (.github/workflows/ci.yml) që ekzekutohet në çdo
> push dhe pull_request te main: checkout, setup-dotnet 10.0.x, restore, build -c Release,
> dotnet test për projektin e testeve, dhe dotnet publish -c Release --no-build.
> Pa deploy dhe pa asnjë sekret.
> ```
>
> Pastaj hap një PR: te faqja e PR-së duhet të shfaqet kontrolli **build-test** me ✔ të gjelbër. Provoje edhe me një test që dështon me qëllim: kontrolli bëhet ❌ i kuq, që tregon pse CI ia vlen. Pastaj ktheje testin.
>
> Me këtë rrugë **S24 dhe S26 nuk duhen**. Në vend të tyre bëj **S24b:** kontrolli ❌ i kuq në PR kur testi dështon, dhe **S26b:** aplikacioni lokal (`dotnet run`) me login që punon. Shembulli i plotë është te repo-ja demo [todoapp-sdd-demo](https://github.com/fisko/todoapp-sdd-demo/blob/feature/spec-kit/.github/workflows/ci.yml).

> 📸 **S23: `deploy.yml` në GitHub.** 📸 **S24: Settings → Secrets.** 📸 **S25: Actions e gjelbër.** 📸 **S26: ndryshimi live.**
> **Çfarë duhet të shohësh:**
> - **S23:** workflow me `on: push` te `main` dhe hapat checkout, setup-dotnet, restore, build, test, publish, deploy. Asnjë fjalëkalim brenda.
> - **S24:** lista e emrave të sekreteve (p.sh. `AZURE_WEBAPP_PUBLISH_PROFILE`) me "Updated ... ago"; vlerat nuk shfaqen kurrë.
> - **S25:** ekzekutim me shenjë të gjelbër ✔ dhe të gjitha hapat të kaluar.
> - **S26:** faqja në `azurewebsites.net` me tekstin e ri, pa bërë deploy me dorë.
>
> *Fotot më poshtë janë nga repo-ja demo [fisko/todoapp-sdd-demo](https://github.com/fisko/todoapp-sdd-demo). Atje workflow-i (`ci.yml`) bën vetëm CI (restore, build, test, publish), **pa** deploy në Azure, prandaj S24 dhe S26 nuk janë. Te ti, `deploy.yml` ka edhe hapin e deploy-t.*
>
> ![S23: workflow në GitHub](img/pjesa3/p3-s23-workflow.png)
>
> ![S25: Actions e gjelbër](img/pjesa3/p3-s25-actions.png)

### Hapi 13: Ruaje në GitHub dhe screenshots

1. Bëj commit të të gjitha **specs/**, `.specify/` dhe kodit; PR përmes **GitHub MCP**, si në Pjesën 1.

   ![PR në repo-n demo](img/pjesa3/p3-pr.png)

   *Shembull real: [PR #1 te todoapp-sdd-demo](https://github.com/fisko/todoapp-sdd-demo/pull/1), me commit të veçantë për çdo hap të Spec Kit dhe CI të gjelbër.*
2. **Mos fshij folderin `specs/`**: është pjesë e dorëzimit.
3. Screenshots: gjatë punës ke shënuar **26 pika 📸 (S1–S26)**. Ruaji me emra si `p3-S06-constitution.png`. Minimumi për dorëzim:
   1. `specify --help` (S1) dhe folderët e shtuar nga Spec Kit (S4)
   2. `constitution.md` (S6)
   3. `spec.md` me historitë dhe kriteret e pranimit (S8)
   4. pyetjet e `clarify` dhe përgjigjet e tua (S9)
   5. `plan.md` (S11) dhe `tasks.md` (S13)
   6. raporti i `analyze` (S14)
   7. `dotnet test` me teste të kaluara (S16)
   8. login-i si përdorues dhe si administrator (S17, S18, S19)
   9. `converge` me "Converged" (S20)
   10. tabela e krahasimit A/B e plotësuar (S21)
   11. Secrets pa vlera (S24) dhe ekzekutimi i gjelbër i **GitHub Actions** (S25)
   12. ndryshimi live pas auto-deploy (S26)

   *Pa Azure (vetëm CI): në vend të S24 dhe S26 dorëzo S24b (kontrolli i kuq në PR) dhe S26b (aplikacioni lokal me login).*

   **Këshilla:** prit vetëm pjesën e rëndësishme të ekranit, dhe **mos shfaq kurrë sekrete, fjalëkalime ose publish profile** (fsheh ose mbulo vlerat para se ta ruash foton).

---

## 2. Siguria dhe cilësia

- **Spec-i nuk është zëvendësim për mendimin.** AI mund të shkruajë një spec që duket profesional por është i gabuar. Ti e lexon dhe e miraton.
- **Fjalëkalimi i administratorit** nuk shkruhet në kod, në spec, në prompt ose në repo. Lokalisht përdor `dotnet user-secrets`; në Azure, **App Settings**.
- **Publish profile ose çelësat** vetëm te GitHub Secrets, kurrë në skedar.
- Testet nuk janë dekor: lexo çfarë testojnë. Një test që e pranon gjithçka nuk vlen.
- Mos përdor "Always allow" për komandat që ndryshojnë Azure ose fshijnë.
- Autentikimi është pjesa më e ndjeshme e aplikacionit. Mos i beso verbërisht kodit të gjeneruar: kontrollo që faqet e mbrojtura kanë `[Authorize]` dhe që rolet kontrollohen në **server**.

---

## 3. Gabime të shpeshta

| Simptoma | Shkaku i mundshëm | Zgjidhja |
|---|---|---|
| `specify` nuk njihet | rruga e uv nuk është në PATH | `uv tool update-shell`, rihap terminalin |
| `specify init` ndalon dhe pret | të pyet për llojin e skripteve | Shto `--script ps` (ose zgjidh `ps` me shigjeta dhe Enter) |
| Komandat `/speckit-...` nuk shfaqen | Chat nuk i ka ngarkuar | Rihap Chat ose VS Code; kontrollo që je në **Agent**; kontrollo që `specify init` u krye në rrënjën e repo-s |
| Komandat shkruhen me pikë ose me vizë | version i ndryshëm | Përdor atë që sugjeron Chat-i (`/speckit-` ose `/speckit.`) |
| Spec-i përmban teknologji | e shkrove në `specify` | Lëre për `plan`; kërko të hiqen detajet teknike nga spec |
| Spec shumë i përgjithshëm | prompti ishte i shkurtër | Ekzekuto `clarify` dhe përgjigju me detaje |
| `implement` ndalon në gabim | build ose migrim dështoi | Lexo gabimin, kërko shkakun, mos lejo "rregullim" që fshin testet |
| Login punon por `Admin` nuk ekziston | administratori fillestar nuk u krijua | Kontrollo konfigurimin (user-secrets lokalisht, App Settings në Azure) |
| Të dhënat e vjetra humben | migrimi u bë gabim | Bëj kopje të `*.db`, kërko plan migrimi në `plan.md` para `implement` |
| Actions: `401` ose "login failed" | sekreti mungon ose është i vjetër | Rigjenero publish profile ose konfiguro OIDC; kontrollo emrin e sekretit |
| Actions kalon por faqja s'ndryshon | po deploj Web App tjetër | Kontrollo emrin e Web App te workflow-i |
| Bashkim konflikt te `.github/` | Spec Kit dhe workflow shtuan skedarë aty | Zgjidh konfliktin dhe mbaj të dy grupet e skedarëve |

---

## 4. Pyetje kontrolli (Pjesa 3)

**1.** Cili është ndryshimi kryesor mes prompt-it të drejtpërdrejtë dhe SDD?

<details>
<summary>Përgjigja</summary>

Te prompti i drejtpërdrejtë kërkesat jetojnë në bisedë dhe AI hamendëson detajet. Te SDD kërkesat shkruhen **para kodit** në skedarë (`spec.md`, `plan.md`, `tasks.md`), rishikohen nga ne dhe ruhen në Git. Kodi del nga ato, jo anasjelltas.

</details>

**2.** Çfarë duhet të ketë `spec.md` dhe çfarë nuk duhet?

<details>
<summary>Përgjigja</summary>

Duhet: **çfarë** dhe **pse**, historitë e përdoruesit, kriteret e pranimit, rastet kufitare. Nuk duhet: teknologjia, klasat, tabelat. Ato shkojnë te `plan.md`.

</details>

**3.** Për çfarë shërben `constitution`?

<details>
<summary>Përgjigja</summary>

Janë rregullat e qëndrueshme të projektit (cilësia, testet, siguria, stili) që AI i konsideron në çdo hap. E shkruajmë një herë dhe i respektohet gjithë projekti.

</details>

**4.** Pse ekzekutojmë `clarify` para `plan`?

<details>
<summary>Përgjigja</summary>

Sepse paqartësitë e specifikimit zgjidhen më lirë para se të bëhet plani dhe kodi. Nëse planifikojmë mbi një spec të paqartë, AI do të hamendësojë dhe gabimet shumëfishohen.

</details>

**5.** Çfarë kontrollon `analyze` dhe çfarë `converge`?

<details>
<summary>Përgjigja</summary>

`analyze` kontrollon **konsistencën e dokumenteve** (spec, plan, tasks) para kodit, p.sh. një kërkesë pa detyrë. `converge` kontrollon **kodin e gatshëm ndaj spec-it** dhe shton detyra nëse diçka mungon.

</details>

**6.** Pse fjalëkalimi i administratorit nuk shkruhet në kod, dhe ku ruhet?

<details>
<summary>Përgjigja</summary>

Kodi shkon në GitHub dhe mbetet në historik edhe nëse fshihet. Lokalisht ruhet te `dotnet user-secrets`, në Azure te **App Settings** (ose Key Vault në projekte reale).

</details>

**7.** Pse nuk mjafton që `dotnet build` kalon për një funksion login?

<details>
<summary>Përgjigja</summary>

Build vetëm tregon që kodi kompilohet, jo që autorizimi është i saktë. Duhen teste dhe provë manuale: një përdorues nuk duhet të fshijë rekordin e tjetrit dhe faqet e mbrojtura duhet të kërkojnë hyrje.

</details>

**8.** Cili është përfitimi i CI/CD me GitHub Actions kundrejt deploy-t me dorë?

<details>
<summary>Përgjigja</summary>

Çdo ndryshim që bashkohet në `main` ndërtohet, testohet dhe deplojohet automatikisht, njësoj çdo herë. Zvogëlon gabimet njerëzore dhe i ndalon ndryshimet që nuk kalojnë testet.

</details>

**9.** Kur ia vlen SDD dhe kur prompti i drejtpërdrejtë?

<details>
<summary>Përgjigja</summary>

SDD ia vlen për funksione të mëdha ose të rëndësishme (autentikim, pagesa), punë në ekip, ose kur duam gjurmë të vendimeve. Prompti i drejtpërdrejtë mjafton për prototipe dhe ndryshime të vogla e të sigurta.

</details>

**10.** Pse nuk e fshijmë folderin `specs/` pasi përfundon funksioni?

<details>
<summary>Përgjigja</summary>

Është dokumentacioni i gjallë i **pse** u ndërtua ashtu: kërkesat, vendimet dhe planin. Ndihmon ekipin e ardhshëm dhe AI-n kur funksioni ndryshohet më vonë.

</details>

---

## 5. Dorëzimi përfundimtar

| Çfarë | Detaje |
|---|---|
| **Linku i repo-s** | me folderët `specs/` dhe `.specify/`, PR-të e bashkuara dhe workflow-n në `.github/workflows/` |
| **Linku i aplikacionit në Azure** | me login që punon (jep emrin e një përdoruesi test; **jo** fjalëkalimin e administratorit). **Pa Azure:** shkruaj në README si niset lokalisht (`dotnet run`, `dotnet user-secrets` për adminin) dhe dorëzo S26b |
| **Screenshots** | minimumi 17 të Pjesës 3 (nga S1–S26, shih Hapin 13), plus ato të Pjesëve 1 dhe 2 |
| **Tabela A/B** | e plotësuar (Hapi 11) |
| **Reflektim (8–10 fjali)** | kur do përdorje SDD dhe kur prompt të drejtpërdrejtë; çfarë të befasoi te spec-i; çfarë gabonte AI; çfarë korrigjove ti |

**Vlerësimi (orientues):**

| Kriteri | Pesha |
|---|---|
| Specifikimi i mirë: spec, clarify, plan, tasks (në repo) | 25% |
| Funksioni login me role punon dhe është i sigurt | 25% |
| Teste xUnit që kalojnë dhe kanë kuptim | 15% |
| CI/CD me GitHub Actions punon (ose vetëm CI, nëse s'ke Azure) | 15% |
| Krahasimi A/B dhe reflektimi | 20% |

⬅️ [Kthehu te Pjesa 2](Pjesa2.md)
