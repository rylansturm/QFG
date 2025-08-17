// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class QFG : ModuleRules
{
	public QFG(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"QFG",
			"QFG/Variant_Platforming",
			"QFG/Variant_Platforming/Animation",
			"QFG/Variant_Combat",
			"QFG/Variant_Combat/AI",
			"QFG/Variant_Combat/Animation",
			"QFG/Variant_Combat/Gameplay",
			"QFG/Variant_Combat/Interfaces",
			"QFG/Variant_Combat/UI",
			"QFG/Variant_SideScrolling",
			"QFG/Variant_SideScrolling/AI",
			"QFG/Variant_SideScrolling/Gameplay",
			"QFG/Variant_SideScrolling/Interfaces",
			"QFG/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
