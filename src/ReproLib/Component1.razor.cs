using Microsoft.AspNetCore.Components;

namespace ReproLib;

/// <summary>
/// A simple component that overrides OnInitialized from ComponentBase.
/// This triggers CS0115 in DocFx when the Razor source generator cannot load.
/// </summary>
public partial class Component1
{
	/// <summary>
	/// Gets or sets a value displayed by the component.
	/// </summary>
	[Parameter]
	public string? Value { get; set; }

	/// <inheritdoc/>
	protected override void OnInitialized()
	{
		base.OnInitialized();
		Value ??= "default";
	}
}
