namespace DontNetCore_ExceptionHandling
{
    public static class OrderService
    {
        public static Order GetOrderById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Order Id");

            // Simulate DB issue
            if (id == 99)
                throw new Exception("Database connection failed");

            return new Order { Id = id, ProductName = "Laptop" };
        }
    }

}
