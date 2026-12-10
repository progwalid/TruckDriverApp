# TruckDriverApp (.NET 10 / MAUI, Android)

## Ouvrir dans Visual Studio
1. Installer **Visual Studio 2026** (ou 2022 17.14 ou plus) avec la charge de travail
   **« Développement d'applications mobiles avec .NET (MAUI) »** et le **SDK .NET 10**.
2. Ouvrir `TruckDriverApp.sln`.
3. Choisir **Android** comme cible (émulateur ou téléphone en mode débogage USB), puis **F5**.
4. Au premier lancement, Visual Studio restaure les paquets NuGet tout seul
   (il faut une connexion internet) et propose d'installer le SDK Android manquant.

## Contenu
- `TruckDriverApp/TruckDriverApp.csproj` : projet MAUI unique, cible `net10.0-android` (Android 7.0 / API 24 minimum).
- Paquets NuGet : `Microsoft.Maui.Controls` 10.0.20 (MAUI) et `Microsoft.Extensions.Logging.Debug` (journal de débogage).
  Les bibliothèques Android viennent de la charge de travail MAUI.
- Aucune base de données externe : les données sont dans la base SQLite d'Android intégrée.

## Générer l'APK
Menu **Générer > Publier** ou, en ligne de commande :
`dotnet publish TruckDriverApp/TruckDriverApp.csproj -f net10.0-android -c Release`
(fichier `.apk` dans `bin/Release/net10.0-android/publish`).

## Si des erreurs apparaissent
- « charge de travail introuvable » : lancer `dotnet workload install maui-android`.
- Après avoir copié de nouveaux fichiers : supprimer les dossiers `bin` et `obj`, puis régénérer.

## Visual Studio affiche des erreurs ? Procédure complète
1. **Fermer Visual Studio**, puis supprimer les dossiers `bin`, `obj` et `.vs` (ils contiennent des chemins
   de l'ancien emplacement du projet et provoquent des erreurs en cascade).
2. **Ne pas garder le projet dans OneDrive** (Bureau / Documents synchronisés) : OneDrive verrouille les
   fichiers pendant la compilation Android. Copier le dossier dans par exemple `C:\Dev\TruckDriverApp`.
3. Ouvrir `TruckDriverApp.sln`, attendre la fin de la restauration NuGet.
4. **Ne jamais utiliser « Exclure du projet » sur le dossier `Platforms`** : il contient `MainActivity.cs` et
   `MainApplication.cs`, sans lesquels l'application Android n'a pas de point d'entrée.
5. Menu **Générer > Nettoyer la solution**, puis **Générer > Régénérer la solution**.
6. Dans l'installeur Visual Studio, vérifier : charge de travail MAUI, SDK .NET 10, SDK Android (API 36) et JDK 21.

Si une erreur persiste, copier ses **deux premières lignes** de la fenêtre « Liste d'erreurs »
(colonnes Code et Description, par ex. `XA5207` ou `NU1605`) : ce code indique la cause exacte.


## Lancer sur Windows (Windows Machine)
- Dans la barre d'outils de Visual Studio, choisir **Windows Machine** dans la liste des cibles (à côté du bouton ▶), puis F5.
- Le projet cible `net10.0-windows10.0.19041.0` et `net10.0-android`. Il fonctionne sur Windows 10 (1809) ou plus récent.
- L'application Windows est « non empaquetée » (`WindowsPackageType=None`) : elle se lance comme un .exe normal.
  Pour la version MSIX, supprimer cette ligne du `.csproj` et activer le mode développeur de Windows.
- Windows et Android utilisent la même base SQLite (`Microsoft.Data.Sqlite`) et le même code de rapport.
  Sous Windows, le PDF utilise Helvetica : les caractères non latins (arabe) y sont remplacés par « ? ».
- Sous Windows, les photos prises ne sont pas réduites (elles gardent leur taille d'origine).
