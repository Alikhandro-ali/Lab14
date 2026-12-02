namespace Lab14;
public static class Shop {
    public static bool Login(string user, string password) => user == "standard_user" && password == "secret_sauce";
    public static decimal Total(decimal price, int quantity) {
        if (price < 0 || quantity < 0) throw new ArgumentOutOfRangeException();
        return price * quantity;
    }
}






