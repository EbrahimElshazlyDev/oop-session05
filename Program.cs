
using C_Assignmentoop3.ClassesShipment.Q.Shipment;
using OOPC_Assignment._4.ClassesShipment.Q.Shipment;
using OOPC_Assignment._5.ClassesShipment.Q.Shipment;
using OOPC_Assignment._5ClassesShipment.Q.Shipment;
using System;


#region Part 01 - Theoretical Questions

// Q1: Object Copying

// a) What happens when you assign one object variable to another?
// The reference is copied, so both variables point to the same object.

// b) Does assigning one object to another create a new object?
// No, it only copies the reference and does not create a new object.

// c) What is the difference between copying an object and copying its reference?
// Copying a reference means sharing the same object.
// Copying an object means creating a new object.


#region Q2 - Shallow Copy vs Deep Copy

// a) What is a Shallow Copy?
// It creates a new object but copies the references of reference-type members.

// b) What is a Deep Copy?
// It creates a new object and new copies of its reference-type members.

// c) What happens to reference-type members in a Shallow Copy?
// They are shared between the original and copied objects.

// d) What happens to reference-type members in a Deep Copy?
// New independent objects are created.

// e) Give one situation where Deep Copy would be safer than Shallow Copy.
// When copying a Customer object that contains an Address object,
// Deep Copy prevents changes to the copied address from affecting the original.

#endregion


#region Q3 - Static Members

// a) What is a static field, and how is it different from an instance field?
// A static field belongs to the class and is shared among all objects.
// An instance field belongs to each individual object.

// b) What is a static method? Can a static method directly access instance members?
// A static method belongs to the class.
// No, it cannot directly access instance members without an object.

// c) What is a static constructor, and when is it executed?
// A static constructor initializes static members.
// It executes automatically once before the class is first used.

// d) What is a static class? Can you create an object from a static class?
// A static class contains only static members.
// No, we cannot create an object from a static class.

#endregion


#region Q4 - Extension Methods

// a) What is an Extension Method?
// It allows adding new methods to an existing type without modifying its source code.

// b) What keyword must be used in the first parameter of an extension method?
// The keyword "this".

// c) Where must an Extension Method be declared?
// Inside a static class, and the method itself must be static.

// d) Can an Extension Method access private members of the class it extends?
// No, it cannot directly access private members.

#endregion


#region Q5 - Partial Classes and Partial Methods

// a) What is a Partial Class?
// It allows splitting one class into multiple files using the partial keyword.

// b) Why would a developer split one class into multiple files?
// To organize code, improve readability, and make large classes easier to maintain.

// c) What is a Partial Method?
// It allows declaring a method in one part of a partial class
// and implementing it in another part.

// d) What happens if a declared partial method has no implementation?
// For an optional partial void method, the compiler removes
// the declaration and its calls.

#endregion

#endregion

// 1. Print System Title
DeliveryUtilities.PrintSystemTitle();
DeliveryUtilities.PrintSeparator();

// 2. Create Delivery Address
DeliveryAddress address = new DeliveryAddress(
    10, "Main Street", "Cairo"
);

// 3. Create Shipments
StandardShipment standard = new StandardShipment(
    "SH001", "Laptop", 3, 20, address
);

ExpressShipment express = new ExpressShipment(
    "SH002", "Mobile", 5, 30, address, 15
);

InternationalShipment international = new InternationalShipment(
    "SH003", "Computer", 8, 40, address,
    "Germany", 50
);

// 4. Reference Assignment
Shipment shipment2 = standard;

Console.WriteLine(
    $"Same Object: {ReferenceEquals(standard, shipment2)}"
);

DeliveryUtilities.PrintSeparator();

// 5. Shallow Copy
Shipment shallow = standard.ShallowCopy();

Console.WriteLine(
    $"Same Shipment Object: {ReferenceEquals(standard, shallow)}"
);

Console.WriteLine(
    $"Same DeliveryAddress Object: {ReferenceEquals(standard.Destination, shallow.Destination)}"
);

DeliveryUtilities.PrintSeparator();

// 6. Deep Copy
Shipment deep = standard.DeepCopy();

Console.WriteLine(
    $"Same DeliveryAddress Object: {ReferenceEquals(standard.Destination, deep.Destination)}"
);

DeliveryUtilities.PrintSeparator();

// 7. Update Tracking Status
standard.UpdateTrackingStatus("In Transit");
express.UpdateTrackingStatus("Out For Delivery");
international.UpdateTrackingStatus("Delivered");

// 8. Extension Methods
Console.WriteLine(standard.GetSummary());

ExpressShipment express1 = express;

Console.WriteLine(express1.GetSummary());
Console.WriteLine(international.GetSummary());

Console.WriteLine(
    $"SH001 Is Delivered: {standard.IsDelivered()}"
);

Console.WriteLine(
    $"SH003 Is Delivered: {international.IsDelivered()}"
);

DeliveryUtilities.PrintSeparator();

// 9. Static Method
Console.WriteLine(
    $"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}"
);

Console.WriteLine("Assignment Completed Successfully!");
