# 💰 LifeBalance

**LifeBalance** est une application desktop Windows de gestion de vie personnelle développée en **C# WinForms (.NET Framework 4.7.2)**.

Elle combine la gestion financière, le suivi des habitudes, la gestion des tâches et les objectifs personnels dans une interface moderne et épurée.

---

## ✨ Fonctionnalités

### 🔐 Authentification
- Inscription et connexion des utilisateurs.
- Hachage des mots de passe avec SHA-256 et sel.
- Verrouillage automatique du compte après 5 tentatives échouées pendant 15 minutes.
- Gestion de session utilisateur.

### 💳 Finances
- **Comptes financiers** — Créer et gérer plusieurs comptes (courant, épargne, etc.) avec devise (TND).
- **Transactions** — Enregistrer les revenus et les dépenses par catégorie.
- **Budgets** — Définir des limites de dépenses par catégorie et période.
- **Objectifs d'épargne** — Fixer des objectifs avec montant cible et contributions suivies.
- **Paiements planifiés** — Programmer des paiements récurrents avec suivi de leur exécution.

### ✅ Tâches (Kanban)
- **Tableaux de tâches** — Organiser les tâches avec une interface de type Kanban.
- **Colonnes personnalisées** — Structurer le workflow (À faire, En cours, Terminé…).
- **Tâches** — Gérer le titre, la description, la priorité, la date d'échéance et la durée estimée.
- **Lien avec les objectifs** — Associer des tâches à des objectifs personnels.

### 🎯 Objectifs personnels
- Définir des objectifs avec description et date cible.
- Suivre le statut et l'avancement des objectifs.

### 🧘 Habitudes
- Créer des habitudes avec une fréquence personnalisée.
- Suivre les réalisations quotidiennes.

### 📊 Tableau de bord
- Vue d'ensemble des tâches actives, habitudes, soldes financiers et budgets.
- Aperçu rapide des tâches à venir.

---

## 📌 Versioning

| Élément | Version |
|---|---|
| **LifeBalance** | `1.0.0.0` |
| **.NET Framework** | `4.7.2` |
| **Entity Framework** | `6.5.2` |
| **Langage** | C# 7.3 |

Le projet suit les principes du [Semantic Versioning](https://semver.org/) (`MAJOR.MINOR.PATCH`).

La version de l'application est définie dans `Properties/AssemblyInfo.cs`.

---

## 🛠️ Prérequis

| Composant | Version requise | Notes |
|---|---|---|
| **OS** | Windows 10 (1803+) / Windows 11 | Windows uniquement (WinForms) |
| **IDE** | JetBrains Rider ou Visual Studio 2022+ | Rider 2024.1+ recommandé |
| **.NET Framework** | 4.7.2 ou supérieur | Runtime nécessaire à l'exécution |
| **.NET Framework Developer Pack** | 4.7.2 | Nécessaire pour compiler le projet |
| **SQL Server** | 2017 / 2019 / 2022 | LocalDB, Express ou Developer Edition |
| **Entity Framework** | 6.5.2 | Version utilisée par le projet |
| **MSBuild** | 17.0+ | Fourni avec Visual Studio 2022 |

---

## 🔍 Vérification de compatibilité

Avant d'installer ou de compiler LifeBalance, il est recommandé de vérifier que l'environnement de la machine respecte les exigences du projet.

Cette vérification s'effectue directement depuis PowerShell, sans installer d'outil supplémentaire ni créer de fichier.

### 1. Vérifier la version de Windows

Exécuter :

```powershell
Get-CimInstance Win32_OperatingSystem |
Select-Object Caption, Version, OSArchitecture
```

Résultats attendus :

- Windows 10 (version 1803 ou supérieure).
- Windows 11.

### 2. Vérifier la version de .NET Framework

Exécuter :

```powershell
Get-ItemProperty `
"HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" |
Select-Object Version, Release, Install
```

Résultats attendus :

- .NET Framework 4.7.2.
- .NET Framework 4.8.
- .NET Framework 4.8.1.

**Important :** .NET Framework 4.x utilise des mises à jour dites *in-place*. Une installation de .NET Framework 4.8 ou 4.8.1 peut donc exécuter une application qui cible .NET Framework 4.7.2.

La présence du runtime ne garantit toutefois pas que le Developer Pack nécessaire à la compilation soit installé.

### 3. Vérifier MSBuild

Exécuter :

```powershell
msbuild -version
```

Version minimale attendue : `17.0`.

Si la commande n'est pas reconnue, ouvrir le terminal développeur de Visual Studio 2022 ou vérifier que MSBuild est installé et accessible.

### 4. Vérifier SQL Server

Pour une instance SQL Server par défaut :

```powershell
sqlcmd -S localhost -E -Q "SELECT @@VERSION;"
```

Pour SQL Server Express :

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -Q "SELECT @@VERSION;"
```

Versions acceptées :

- SQL Server 2017.
- SQL Server 2019.
- SQL Server 2022.

### 5. Vérifier Entity Framework et la configuration C#

Depuis la racine du projet :

```powershell
Select-String `
-Path ".\packages.config", ".\LifeBalance.csproj" `
-Pattern "EntityFramework|LangVersion|TargetFrameworkVersion" `
-ErrorAction SilentlyContinue
```

Vérifier les valeurs suivantes :

- Entity Framework : `6.5.2`.
- Langage C# : `7.3`.
- Framework cible : `.NET Framework 4.7.2`.

Les valeurs doivent correspondre aux dépendances et à la configuration réellement utilisées par le projet.

### 6. Vérifier l'existence de la base de données

Exécuter :

```powershell
sqlcmd -S localhost -E -Q "SELECT name FROM sys.databases WHERE name = 'LifeBalanceDB';"
```

La base de données `LifeBalanceDB` doit apparaître dans les résultats.

Pour SQL Server Express, remplacer `localhost` par `.\SQLEXPRESS`.

### 7. Tableau de validation

Comparer les résultats obtenus avec les exigences ci-dessous :

| Composant | Version attendue | Résultat |
|---|---|---|
| Windows | Windows 10 (1803+) / 11 | À vérifier |
| .NET Framework | 4.7.2 ou supérieur | À vérifier |
| .NET Framework Developer Pack | 4.7.2 | À vérifier |
| SQL Server | 2017 ou supérieur | À vérifier |
| Entity Framework | 6.5.2 | À vérifier |
| C# | 7.3 | À vérifier |
| MSBuild | 17.0 ou supérieur | À vérifier |
| LifeBalanceDB | Base de données accessible | À vérifier |

### 8. Interprétation des résultats

| Statut | Signification |
|---|---|
| ✅ **COMPATIBLE** | La version respecte les exigences du projet. |
| ⚠️ **ATTENTION** | Une différence ou une restriction doit être examinée. |
| ❌ **INCOMPATIBLE** | Une dépendance obligatoire ne respecte pas les exigences. |
| 🔵 **NON VÉRIFIÉ** | La vérification n'a pas encore été effectuée. |

**Important :** Cette procédure permet de contrôler manuellement les versions installées. Elle ne réalise pas automatiquement leur comparaison et ne remplace pas un test de compilation.

---

## 🧪 Compatibilité testée

### Compatibilité des plateformes et dépendances

| Composant | Versions compatibles | Non supporté |
|---|---|---|
| **.NET Framework** | 4.7.2, 4.8, 4.8.1 | .NET Core / .NET 5-9 |
| **SQL Server** | 2017, 2019, 2022 | SQL Server 2016 et antérieur |
| **Windows** | 10 (1803+), 11 | Windows 7 / 8 |
| **IDE** | Rider 2024.1+, Visual Studio 2022 | Visual Studio 2019 et antérieur |
| **Entity Framework** | EF6 6.5.x (version utilisée : 6.5.2) | EF Core |

### Remarques sur la compatibilité

- Le projet cible spécifiquement `.NET Framework 4.7.2`.
- Les versions 4.8 et 4.8.1 du .NET Framework peuvent exécuter une application ciblant 4.7.2.
- Le Developer Pack est nécessaire pour compiler une application ciblant .NET Framework 4.7.2.
- Entity Framework 6 et Entity Framework Core sont deux technologies différentes. EF Core n'est pas un remplacement direct dans cette architecture Database-First basée sur `.edmx`.
- Les versions autres que celle déclarée dans le projet doivent être validées par une compilation et des tests.

> **Évolution prévue :** Une migration vers une architecture multiplateforme avec Avalonia est envisagée. Les versions .NET modernes ne sont pas supportées par la version actuelle de LifeBalance.

---

## ⚙️ Configuration & Installation

### 1. Cloner le projet

```bash
git clone <url-du-repo>
cd LifeBalance
```

### 2. Démarrer SQL Server

SQL Server doit être en cours d'exécution.

Pour identifier les services SQL Server disponibles :

```powershell
Get-Service *SQL*
```

Pour une instance par défaut :

```powershell
Start-Service -Name "MSSQLSERVER"
```

Pour une instance SQL Server Express :

```powershell
Start-Service -Name 'MSSQL$SQLEXPRESS'
```

Il est également possible de démarrer le service depuis :

`services.msc` → SQL Server → Démarrer.

### 3. Créer la base de données

Exécuter le script SQL inclus dans le projet.

Pour une instance par défaut :

```powershell
sqlcmd -S localhost -E -i "Scripts\CreateDatabase.sql"
```

Pour SQL Server Express :

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -i "Scripts\CreateDatabase.sql"
```

Cette opération crée la base `LifeBalanceDB` avec les 16 tables nécessaires.

### 4. Configurer la connexion

La chaîne de connexion se trouve dans `App.config`.

Configuration pour une instance SQL Server par défaut :

```xml
<connectionStrings>
  <add name="LifeBalanceDBEntities"
       connectionString="metadata=res://*/Models.LifeBalanceModel.csdl|
                         res://*/Models.LifeBalanceModel.ssdl|
                         res://*/Models.LifeBalanceModel.msl;
                         provider=System.Data.SqlClient;
                         provider connection string=&quot;
                           data source=localhost;
                           initial catalog=LifeBalanceDB;
                           integrated security=True;
                           trustservercertificate=True;
                           MultipleActiveResultSets=True;
                           App=EntityFramework&quot;"
       providerName="System.Data.EntityClient" />
</connectionStrings>
```

**Si nécessaire, modifier `data source=localhost`** selon le nom de l'instance SQL Server :

```text
localhost
.\SQLEXPRESS
localhost\MONINSTANCE
```

Pour SQL Server Express, par exemple :

```text
data source=.\SQLEXPRESS;
```

**Sans droits administrateur : SQL Server LocalDB**

Si le service SQL Server ne peut pas être démarré, LocalDB fonctionne au niveau utilisateur :

```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i "Scripts\CreateDatabase.sql"
```

Puis utiliser dans `App.config` :

```text
data source=(localdb)\MSSQLLocalDB;
```

---

## 🚀 Lancement

### Avec JetBrains Rider

1. Ouvrir `LifeBalance.slnx` dans Rider.
2. Vérifier la configuration du SDK et du framework cible.
3. Restaurer les packages NuGet si nécessaire.
4. Sélectionner la configuration `Debug`.
5. Appuyer sur **Shift + F10** ou cliquer sur le bouton ▶.

### Avec Visual Studio 2022

1. Ouvrir la solution `LifeBalance`.
2. Vérifier que le Developer Pack .NET Framework 4.7.2 est installé.
3. Restaurer les packages NuGet si nécessaire.
4. Sélectionner la configuration `Debug`.
5. Compiler et démarrer le projet.

### En ligne de commande

**Compilation :**

```powershell
msbuild LifeBalance.csproj /p:Configuration=Debug
```

Si MSBuild n'est pas accessible depuis le PATH :

```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" LifeBalance.csproj /p:Configuration=Debug
```

**Exécution :**

```powershell
.\bin\Debug\LifeBalance.exe
```

### Première utilisation

1. L'écran de **connexion** s'affiche au lancement.
2. Cliquer sur **S'inscrire** pour créer un compte.
3. Se connecter avec les identifiants créés.
4. Le **tableau de bord** affiche la vue d'ensemble de l'application.

---

## 🏗️ Architecture du projet

```text
LifeBalance/
├── Program.cs                     # Point d'entrée
├── App.config                     # Configuration & connexion DB
├── packages.config                # Dépendances NuGet
├── LifeBalance.csproj             # Projet .NET Framework 4.7.2
├── LifeBalance.slnx               # Solution
├── README.md                      # Documentation
│
├── Forms/                         # Interface WinForms (.cs + .Designer.cs)
│   ├── FormLogin.cs               # Écran de connexion
│   ├── FormRegister.cs            # Écran d'inscription
│   ├── FormPrincipal.cs           # Tableau de bord principal
│   ├── FormTaches.cs              # Gestion des tâches (Kanban)
│   ├── FormHabitudes.cs           # Suivi des habitudes
│   ├── FormComptes.cs             # Gestion des comptes financiers
│   ├── FormTransactions.cs        # Transactions financières
│   ├── FormBudgetsEpargne.cs      # Budgets & objectifs d'épargne
│   ├── FormCategories.cs          # Gestion des catégories
│   ├── FormObjectifs.cs           # Objectifs personnels
│   └── Form1.cs                   # Formulaire de test (non utilisé)
│
├── Models/                        # Modèle Entity Framework (Database-First)
│   ├── LifeBalanceModel.edmx      # Modèle EF
│   ├── LifeBalanceModel.tt        # T4 : génération des entités
│   ├── LifeBalanceModel.Context.tt # T4 : génération du DbContext
│   ├── LifeBalanceModel.Context.cs # DbContext auto-généré
│   ├── LifeBalanceModel.cs        # En-tête généré
│   ├── Utilisateurs.cs            # Entité Utilisateurs
│   ├── Categories.cs              # Entité Categories
│   ├── Budgets.cs                 # Entité Budgets
│   ├── ComptesFinanciers.cs       # Entité ComptesFinanciers
│   ├── TransactionsFinancieres.cs # Entité TransactionsFinancieres
│   ├── Taches.cs                  # Entité Taches
│   ├── ColonnesTaches.cs          # Entité ColonnesTaches
│   ├── TableauxTaches.cs          # Entité TableauxTaches
│   ├── Habitudes.cs               # Entité Habitudes
│   ├── RealisationsHabitudes.cs   # Entité RealisationsHabitudes
│   ├── ObjectifsPersonnels.cs     # Entité ObjectifsPersonnels
│   ├── ObjectifsEpargne.cs        # Entité ObjectifsEpargne
│   ├── ContributionsEpargne.cs    # Entité ContributionsEpargne
│   ├── PaiementsPlanifies.cs      # Entité PaiementsPlanifies
│   └── EnregistrementsIdempotence.cs # Entité Idempotence
│
├── Services/                      # Logique transversale
│   └── SessionUtilisateur.cs      # Gestion de la session utilisateur
│
├── UI/                            # Aides à la présentation
│   └── ThemeLifeBalance.cs        # Thème UI (couleurs, styles, composants)
│
├── Scripts/                       # Scripts de base de données
│   └── CreateDatabase.sql         # Script de création de la BDD
│
├── Properties/                    # AssemblyInfo, Settings, Resources
└── packages/                      # Packages NuGet (EF 6.5.2)
```

---

## 🗄️ Schéma de la base de données

```mermaid
erDiagram
    Utilisateurs ||--o{ Categories : possède
    Utilisateurs ||--o{ ComptesFinanciers : possède
    Utilisateurs ||--o{ Budgets : possède
    Utilisateurs ||--o{ Habitudes : possède
    Utilisateurs ||--o{ ObjectifsEpargne : possède
    Utilisateurs ||--o{ ObjectifsPersonnels : possède
    Utilisateurs ||--o{ TableauxTaches : possède
    Utilisateurs ||--o{ PaiementsPlanifies : possède
    Utilisateurs ||--o{ EnregistrementsIdempotence : possède

    Categories ||--o{ Budgets : catégorise
    Categories ||--o{ TransactionsFinancieres : catégorise
    Categories ||--o{ Taches : catégorise
    Categories ||--o{ PaiementsPlanifies : catégorise

    ComptesFinanciers ||--o{ TransactionsFinancieres : contient

    TableauxTaches ||--o{ ColonnesTaches : contient
    ColonnesTaches ||--o{ Taches : contient
    Taches }o--o{ ObjectifsPersonnels : "liée à"

    Habitudes ||--o{ RealisationsHabitudes : suit
    ObjectifsEpargne ||--o{ ContributionsEpargne : reçoit
    TransactionsFinancieres ||--o{ ContributionsEpargne : finance
    TransactionsFinancieres ||--o{ PaiementsPlanifies : exécute
```

---

## 🔧 Dépannage

| Problème | Solution |
|---|---|
| `Impossible de démarrer le service MSSQLSERVER` | Lancer PowerShell en administrateur et vérifier le nom du service SQL Server. |
| `A network-related error... SQL Server` | Vérifier que SQL Server est démarré avec `Get-Service *SQL*`. |
| `Login timeout expired` | Vérifier le `data source` dans `App.config` et le nom de l'instance SQL Server. |
| `The underlying provider failed on Open` | SQL Server n'est pas démarré ou le `data source` ne correspond pas à l'instance. Démarrer le service, ou utiliser LocalDB (voir ci-dessus). |
| `La base de données 'LifeBalanceDB' n'existe pas` | Exécuter `Scripts\CreateDatabase.sql` via `sqlcmd`. |
| `MSB3644: assemblys de référence introuvables` | Installer le .NET Framework 4.7.2 Developer Pack ou vérifier que le targeting pack est installé. |
| `The type or namespace name 'EntityFramework' could not be found` | Vérifier les références Entity Framework et restaurer les packages NuGet. |
| `sqlcmd n'est pas reconnu` | Installer les outils en ligne de commande SQL Server ou vérifier leur présence dans le PATH. |
| `msbuild n'est pas reconnu` | Utiliser le Developer PowerShell de Visual Studio 2022 ou vérifier l'installation de MSBuild. |
| Erreur de connexion à la base de données | Vérifier la chaîne de connexion, l'instance et les droits d'accès de l'utilisateur Windows. |

---

## 📄 Licence

Projet personnel — Tous droits réservés.