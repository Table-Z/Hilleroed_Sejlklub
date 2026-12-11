using Core_lib.ErrorHandler;
using Core_lib.Models;
using Core_lib.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test_Hillerød_Sejlklub.Repo
{
    [TestClass]
    public class RepositoryTests2x
    {
        private static string CaptureOutput(Action action)
        {
            var original = Console.Out;
            using var output = new StringWriter();
            try
            {
                Console.SetOut(output);
                action();
                return output.ToString();
            }
            finally
            {
                Console.SetOut(original);
            }
        }

        private static Boat MakeBoat(int id = 1, string name = "Laser", State state = State.Available)
        {
            var type = new BoatType(id, name, 1.8, 0.2, 4.2, 1.4, 60, "ILCA", 2020, "None");
            var boatState = new BoatState(id, "Ready", state);
            return new Boat(id, type, "ABC1234", $"{id:D14}", boatState);
        }


        [TestMethod]
        public void BoatRepov2_PerformsCrudSearchAndOutput()
        {
            var repo = new BoatRepov2();
            var boat = MakeBoat();
            Assert.IsTrue(repo.Create(boat));
            Assert.IsFalse(repo.Create(MakeBoat()));
            Assert.AreSame(boat, repo.Read(1));
            Assert.IsNull(repo.Read(99));
            Assert.AreSame(boat, repo.SearchBoats(1));
            Assert.AreSame(boat, repo.Searchboat("laser"));
            Assert.IsNull(repo.Searchboat("not found"));
            CollectionAssert.AreEqual(new[] { boat }, repo.SearchByState(State.Available));
            Assert.IsTrue(repo.Update(1, "Dinghy", "Repairing", 2.5));
            Assert.AreEqual("Dinghy", boat.BoatType!.Name);
            Assert.AreEqual("Repairing", boat.BoatState.Info);
            Assert.AreEqual(2.5, boat.BoatType.MaxCleareance);
            Assert.IsFalse(repo.Update(99, "Other", "Info", 1));
            Assert.ThrowsExactly<BoatException>(() => repo.Update(1, "", "Info", 1));
            Assert.IsFalse(repo.Deletev2("missing"));
            Assert.IsTrue(repo.Deletev2(boat.HIN));
            Assert.IsFalse(repo.Delete(1));
            Assert.AreEqual("vi har 0 både i vores klub ", repo.ToString());
            Assert.IsTrue(repo.Create(boat));
            StringAssert.Contains(CaptureOutput(repo.Printbåde), "Dinghy");
            Assert.IsTrue(repo.Delete(1));
            Assert.IsFalse(repo.Delete(1));
        }


    

        [TestMethod]
        public void BoatRepo_PerformsCrudSearchAndReturnsReadSnapshot()
        {
            var repo = new BoatRepo();
            var boat = MakeBoat();
            repo.Create(boat);
            repo.Create(MakeBoat(2, "Skiff", State.Repair));

            var snapshot = repo.Read();
            Assert.HasCount(2, snapshot);
            snapshot.Clear();
            Assert.HasCount(2, repo.Read());
            Assert.AreSame(boat, repo.FindExact(1));
            Assert.IsNull(repo.FindExact(99));
            CollectionAssert.AreEqual(new[] { boat, repo.FindExact(2)! }, repo.SearchByHin("000000"));
            CollectionAssert.AreEqual(new[] { boat }, repo.SearchByState(State.Available));
            Assert.IsTrue(repo.Update(1, "12345678901234", 2024));
            Assert.AreEqual("12345678901234", boat.HIN);
            Assert.AreEqual(2024, boat.BoatType!.BuildYear);
            Assert.IsFalse(repo.Update(99, "12345678901234", 2024));
            Assert.ThrowsExactly<BoatException>(() => repo.Update(1, "invalid", 2024));
            Assert.IsFalse(repo.Delete(99));
            Assert.IsTrue(repo.Deletev2("12345678901234"));
            Assert.IsFalse(repo.Deletev2("missing"));
            Assert.AreEqual("boats with 1 boats", repo.ToString());
            StringAssert.Contains(CaptureOutput(repo.PrintMenu), "Skiff");
            Assert.IsTrue(repo.Delete(2));
            Assert.IsEmpty(repo.Read());
        }

    } 
}
