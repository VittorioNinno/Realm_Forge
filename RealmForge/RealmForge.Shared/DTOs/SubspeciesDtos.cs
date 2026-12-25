using System;
using System.Collections.Generic;
using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	/// <summary>
	/// Localized subspecies or lineage response DTO, including exclusive traits.
	/// </summary>
	public record SubspeciesResponseDto(
		Guid Id,
		string Name,
		string Description,
		int? BaseSpeedOverrideInFeet,
		RulesetVersion Ruleset,
		bool IsOfficialSRD,
		List<TraitResponseDto> Traits,
		bool CanEdit = false,
		ContentSource? Source = null,
ContentVisibility Visibility = ContentVisibility.Public,

		//	Rule effects the sheet applies (Homebrew)
		List<RuleEffect>? Effects = null,

		//	The species it belongs to (a link to a lineage opens the species with it)
		Guid? SpeciesId = null
	);

	///	<summary>
	///	Payload DTO for creating a subspecies along with its localized entries and exclusive traits.
	///	</summary>
	public record CreateSubspeciesDto(
		int? BaseSpeedOverrideInFeet,
		RulesetVersion Ruleset,
		List<SubspeciesTranslationDto> Translations,
		List<CreateTraitDto>? Traits = null,
		ContentVisibility Visibility = ContentVisibility.Private,
		List<RuleEffect>? Effects = null
	);

	///	<summary>
	///	Payload DTO for updating an existing subspecies.
	///	</summary>
	public record UpdateSubspeciesDto(
		Guid Id,
		int? BaseSpeedOverrideInFeet,
		RulesetVersion Ruleset,
		List<SubspeciesTranslationDto> Translations,
		ContentVisibility Visibility = ContentVisibility.Private,
		List<RuleEffect>? Effects = null
	);

	///	<summary>
	///	Localized translation entry for subspecies creation and seeding.
	///	</summary>
	public record SubspeciesTranslationDto(
		LanguageCode Language,
		string Name,
		string Description
	);
}