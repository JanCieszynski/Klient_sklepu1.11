class Program
{
	static void Main(string[] args)
	{
		KlientSklepu klient1 = new KlientSklepu("Jan","Cieszyński","Kwiatowa 12, Poznan","111111111","jan.cieszynski1@gmail.com",new DateTime(2005, 5, 20),7000);
		klient1.SprawdzSaldo();
		klient1.ZlozZamowienie("Telwizor", 3000.0);
		klient1.DodajDoUlubionych("Led");
		klient1.ZmienDane(nowyAdres: " Sasankowa 2 , Poznan");
		klient1.SprawdzSaldo();
	}
}