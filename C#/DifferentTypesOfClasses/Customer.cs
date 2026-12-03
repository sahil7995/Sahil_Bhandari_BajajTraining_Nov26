namespace DifferentTypesOfClasses;

internal class Customer : Person
{
    public int CustomerId {  get; set; }
    public override string ChangeAddress(int socialId, string newAddress)
    {
        return $"Address changed from {Address} for SocialId {socialId} to {newAddress}";
    }
}
