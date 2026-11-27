namespace SmallExamples;

// Runnable demos of the C# 15 features that ship with .NET 11.
// The union type demo is in the PartnerNameFilter of SampleApi.ModelBindingInjection.
// The memory safety feature is not here, because it needs <LangVersion>preview</LangVersion> for the whole project.
public class CSharp15Demo
{
    [Fact]
    public void CollectionExpressionArguments()
    {
        // The with(...) element passes arguments to the constructor of the collection.
        HashSet<string> partners = [with(StringComparer.OrdinalIgnoreCase), "helloexo", "HELLOEXO", "yesncf"];
        List<int> paymentIds = [with(capacity: 16), 1, 2];

        Assert.Equal(2, partners.Count);
        Assert.True(paymentIds.Capacity >= 16);
    }

    [Fact]
    public void ClosedHierarchy()
    {
        // The switch has no default arm, because the compiler knows each direct descendant of PartnerLookup.
        static string Describe(PartnerLookup lookup) => lookup switch
        {
            PartnerFound(var name) => $"found {name}",
            PartnerMissing => "missing",
        };

        Assert.Equal("found helloexo", Describe(new PartnerFound("helloexo")));
        Assert.Equal("missing", Describe(new PartnerMissing()));
    }

    [Fact]
    public void ExtensionIndexer()
    {
        IEnumerable<int> paymentIds = Enumerable.Range(1, 5);

        Assert.Equal(3, paymentIds[2]);
    }

    [Fact]
    public void LabeledBreakAndContinue()
    {
        int[][] amountsPerPartner = [[1, 2], [0, 100], [3, -1, 4], [5]];
        var sum = 0;
        int? firstNegativeRow = null;

        rows: for (var row = 0; row < amountsPerPartner.Length; row++)
        {
            foreach (var amount in amountsPerPartner[row])
            {
                if (amount == 0)
                {
                    continue rows; // At a 0, skip the rest of the row.
                }
                if (amount < 0)
                {
                    firstNegativeRow = row;
                    break rows; // Stop at the first negative amount.
                }
                sum += amount;
            }
        }

        Assert.Equal(1 + 2 + 3, sum);
        Assert.Equal(2, firstNegativeRow);
    }

    [Fact]
    public void NonVirtualStaticInterfaceMember()
    {
        // C# 15 also allows this member on runtimes with no default interface implementation support.
        Assert.Equal(101m, IAmountRules.AddFee(100m));
    }
}

public closed record PartnerLookup;
public record PartnerFound(string Name) : PartnerLookup;
public record PartnerMissing : PartnerLookup;

public static class SequenceIndexer
{
    extension(IEnumerable<int> sequence)
    {
        public int this[int index] => sequence.ElementAt(index);
    }
}

public interface IAmountRules
{
    public static decimal AddFee(decimal amount) => amount + 1;
}
