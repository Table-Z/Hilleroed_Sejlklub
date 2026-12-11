using Core_lib.ErrorHandler;
using Core_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test_Hillerød_Sejlklub.Models
{
    [TestClass]
    public class ModelTests
    {
        private static Boat MakeBoat()
        {
            var type = new BoatType(1, "Laser", 1.8, 0.2, 4.2, 1.4, 60, "ILCA", 2020, "intet");
            var state = new BoatState(1, "klar", State.Available);
            return new Boat(1, type, "abc1234", "ABCDEFGHIJKLMN", state);
        }


        [TestMethod]

        public void BoatTypeTest()
        {
            BoatType boatType = new BoatType(1, "TERA", 2.08, 2.37, 2.87, 1.23, 39.00, "Optimistjolle", 2018, "intet");
            var boat = MakeBoat();
            Assert.AreEqual(1, boatType.Id);
            Assert.AreEqual("TERA", boatType.Name);
            Assert.AreEqual(2.08, boatType.MaxCleareance);
            Assert.AreEqual(2.37, boatType.Draft);
            Assert.AreEqual(2.87, boatType.Length);
            Assert.AreEqual(1.23, boatType.Wide);
            Assert.AreEqual(39.00, boatType.DryWheight);
            Assert.AreEqual("Optimistjolle", boatType.Model);
            Assert.AreEqual(2018, boatType.BuildYear);
            Assert.AreEqual("intet", boatType.EngineDetails);

            boatType.Name = new string("Laser");
            Assert.AreEqual("Laser", boatType.Name);
            Assert.ThrowsExactly<BoatException>(() => boatType.Name = " ");
            Assert.ThrowsExactly<BoatException>(() => boatType.Name = new string('x', 41));
            Assert.ThrowsExactly<BoatException>(() => boatType.Name = null);


        }

        [TestMethod]
        public void BoatStatetest()
        {
            var boatState = new BoatState(4, "Ready", State.Available);
            Assert.AreEqual(4, boatState.Id);
            Assert.AreEqual("Ready", boatState.Info);

            boatState.state = State.Repair;
            Assert.AreEqual(State.Repair, boatState.state);
            Assert.ThrowsExactly<BoatException>(() => boatState.Info = "");
            Assert.ThrowsExactly<BoatException>(() => boatState.Info = null);
            StringAssert.Contains(boatState.ToString()!, "Repair");

        }

        [TestMethod]
        public void Boattest()
        {
            var boat = MakeBoat();

            Assert.AreEqual("ABCDEFGHIJKLMN", boat.HIN);
            Assert.AreEqual("ABC1234", boat.Sailnumber);
            Assert.AreEqual(1, boat.Id);
            boat.HIN = "12345678901234";
            Assert.AreEqual("12345678901234", boat.HIN);
            boat.Sailnumber = "xyz9876";
            Assert.AreEqual("XYZ9876", boat.Sailnumber);
            Assert.ThrowsExactly<BoatException>(() => boat.HIN = "short");
            Assert.ThrowsExactly<BoatException>(() => boat.HIN = "              ");
            Assert.ThrowsExactly<BoatException>(() => boat.HIN = null!);
            Assert.ThrowsExactly<BoatException>(() => boat.Sailnumber = "AB12345");
            Assert.ThrowsExactly<BoatException>(() => boat.Sailnumber = "ABC123X");
            Assert.ThrowsExactly<BoatException>(() => boat.Sailnumber = null!);
            StringAssert.Contains(boat.ToString()!, "XYZ9876");
        }

        [TestMethod]
        public void BoatMissingTypeOrStatetest()
        {
            var type = new BoatType(1, "Laser", 1, 1, 1, 1, 1, "Model", 2020, "Engine");
            var state = new BoatState(1, "Ready", State.Available);

            Assert.ThrowsExactly<BoatException>(() =>
                new Boat(1, null!, "ABC1234", "ABCDEFGHIJKLMN", state));
            Assert.ThrowsExactly<BoatException>(() =>
                new Boat(1, type, "ABC1234", "ABCDEFGHIJKLMN", null!));


        }
    }
}