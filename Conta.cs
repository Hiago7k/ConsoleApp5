class Conta 
{
    private string titular;
    private int numeroDaConta;
    private decimal sáldo;
    private decimal limite;

    public string Titular 
    {
        get { return titular; }
        set { titular = value; }
    }

    public int NumeroDaConta 
    {
        get { return numeroDaConta; }
        set { numeroDaConta = value; }
    }

    public decimal Sáldo 
    {
        get { return sáldo; }
        set { sáldo = value; }
    }

    public decimal Limite 
    {
        get { return limite; }
        set { limite = value; }
    }

    public void DetalhesDaConta()
    {
        Console.WriteLine($"Titular {Titular}");
        Console.WriteLine($"Numero da conta: {numeroDaConta}");
        Console.WriteLine($"Limite: {limite}");
        Console.WriteLine($"Saldo: {sáldo}");

    }
}