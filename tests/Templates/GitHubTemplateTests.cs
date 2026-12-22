using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.TemplateEngine.Authoring.TemplateVerifier;
using System.Text.RegularExpressions;

namespace HandyS11.Templates.Tests.Templates;

public partial class GitHubTemplateTests
{
    private const string ScrubbedPin = "0000000000000000000000000000000000000000 # v0.0.0";

    private static readonly string TemplatePath =
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "src", "content", "github"));

    [GeneratedRegex(@"(?<=\buses: [\w.-]+/[\w./-]+@)[0-9a-f]{40} # v\d+\.\d+\.\d+")]
    private static partial Regex ActionPinRegex();

    [Fact]
    public async Task GitHub_DefaultInstantiationAsync()
    {
        TemplateVerifierOptions options = new TemplateVerifierOptions("handys11-github")
        {
            TemplatePath = TemplatePath,
            DisableDiffTool = true
        }.WithCustomScrubbers(ActionPinScrubber());

        VerificationEngine engine = new(NullLogger.Instance);
        await engine.Execute(options);
    }

    [Fact]
    public async Task GitHub_WithCustomNameAsync()
    {
        TemplateVerifierOptions options = new TemplateVerifierOptions("handys11-github")
        {
            TemplatePath = TemplatePath,
            TemplateSpecificArgs = ["--name", "MyProject"],
            DisableDiffTool = true
        }.WithCustomScrubbers(ActionPinScrubber());

        VerificationEngine engine = new(NullLogger.Instance);
        await engine.Execute(options);
    }

    // Dependabot bumps the pins in the template but not in the snapshots: mask them so a bump alone passes. Only a
    // full SHA with its "# vX.Y.Z" comment is masked, so an action that is not pinned that way still fails.
    private static ScrubbersDefinition ActionPinScrubber() =>
        ScrubbersDefinition.Empty.AddScrubber(sb =>
        {
            string scrubbed = ActionPinRegex().Replace(sb.ToString(), ScrubbedPin);
            sb.Clear().Append(scrubbed);
        }, "yml");
}
