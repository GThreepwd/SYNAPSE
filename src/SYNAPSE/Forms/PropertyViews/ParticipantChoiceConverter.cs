using System.ComponentModel;

namespace SYNAPSE.Forms.PropertyViews;

internal sealed class ParticipantChoiceConverter : StringConverter
{
  public override bool GetStandardValuesSupported(ITypeDescriptorContext? context) => true;
  public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context) => false;

  public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context)
  {
    if(context?.Instance is not ParticipantProperties view)
      return new(Array.Empty<string>());

    return new(context.PropertyDescriptor?.Name == nameof(ParticipantProperties.Anbieter)
      ? ParticipantChoices.Providers(view.Project)
      : ParticipantChoices.Models(view.Project, view.Anbieter).Prepend("").ToArray());
  }
}
