# Building the production source

The compiled runtime assemblies are distributed in the mod's Assemblies folders.
This directory contains production source and portable build projects.

Run `dotnet build <project.csproj> -c Release`. Output and intermediate files go
to the current user's local application-data directory, outside installed mods.
Override `FIPBuildRoot` to use another external build directory. Debug symbols
are disabled so machine-specific PDB paths do not enter distributed assemblies.

Projects using local compatibility references require `RimWorldReferenceDirectory`
(or the `RIMWORLD_REFERENCE_DIR` environment variable). The Interaction Bubbles
project also accepts `InteractionBubblesAssembly` for its optional dependency.
Copy only the reviewed runtime assembly into its matching Assemblies folder.
Build caches, test output and internal work notes are not release content.
