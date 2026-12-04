namespace session03
{
    class Program
    {
        static void Main()
        {
            #region Theoretical Questions

            #region Question 1 (a)
            // a.What is the difference between Method Overloading and Method Overriding?
            //Overloading is a feature that allows a class to have multiple methods with the same name but different parameters
            // It is resolved at compile time.
            //Overriding is a feature that allows a subclass to provide a specific implementation of a method that is already defined in its superclass.
            //It is resolved at runtime.
            #endregion

            #region Question 1 (b)
            //b.What is the difference between Static Binding and Dynamic Binding?
            //Static binding is a process of linking a method call to the method definition at compile time.
            //Dynamic binding is a process of linking a method call to the method definition at runtime.
            #endregion

            #region Question 2 (a)
            //a.What is the purpose of the sealed keyword when applied to a class?
            //The sealed keyword is used to prevent a class from being inherited.
            //When a class is marked as sealed, it cannot be used as a base class for any other class.
            #endregion

            #region Question 2 (b)
            //b.What is the difference between a sealed class and a sealed method?
            //A sealed class is a class that cannot be inherited
            //while a sealed method is a method that cannot be overridden in a derived class.
            #endregion

            #region Question 2 (c)
            //c.Can a sealed method be overridden? Why?
            //No, a sealed method cannot be overridden because it is marked as final and cannot be changed in any derived class.
            #endregion

            #endregion
        }
    }
}
