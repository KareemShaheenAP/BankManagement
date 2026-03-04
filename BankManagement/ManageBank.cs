
namespace BankManagement
{
    public class ManageBank()
    {
        private readonly List<Bank> _banks = new();
        public Bank AddBank(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Bank name cannot be empty.", nameof(name));

            var bank = new Bank(name);
            _banks.Add(bank);
            return bank;
        }
    }
}