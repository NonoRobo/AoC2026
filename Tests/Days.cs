using AoCTools.Frame.TwoDimensions;
using AoCTools.Loggers;
using AoCTools.Workers;
using NUnit.Framework;
using System.IO;

namespace AoC2026_Tests
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    public class Days
    {
        private string GetDataPath(int day, string append = "")
        {
            return Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "Days", $"{day:00}{append}.txt");
        }

        private void TestOneStar(IWorker worker, string dataPath, long expectedResult, SeverityLevel logLevel = SeverityLevel.Always)
        {
            var work = worker.WorkOneStar(dataPath, logLevel);
            Assert.That(work, Is.EqualTo(expectedResult), $"One Star returned {work}, expected {expectedResult}.");
        }

        private void TestOneStar_String(IWorker worker, string dataPath, string expectedResult, SeverityLevel logLevel = SeverityLevel.Always)
        {
            var work = worker.WorkOneStar_String(dataPath, logLevel);
            Assert.That(work, Is.EqualTo(expectedResult), $"One Star returned {work}, expected {expectedResult}.");
        }

        private void TestTwoStars(IWorker worker, string dataPath, long expectedResult, SeverityLevel logLevel = SeverityLevel.Always)
        {
            var work = worker.WorkTwoStars(dataPath, logLevel);
            Assert.That(work, Is.EqualTo(expectedResult), $"Two Stars returned {work}, expected {expectedResult}.");
        }

        private void TestTwoStars_String(IWorker worker, string dataPath, string expectedResult, SeverityLevel logLevel = SeverityLevel.Always)
        {
            var work = worker.WorkTwoStars_String(dataPath, logLevel);
            Assert.That(work, Is.EqualTo(expectedResult), $"Two Stars returned {work}, expected {expectedResult}.");
        }

        [Test]
        public void Day01()
        {
            TestOneStar(new AoC2026.Workers.Day01(), GetDataPath(1), 60660620);
            TestTwoStars(new AoC2026.Workers.Day01(), GetDataPath(1), 506810304);
        }

        [Test]
        public void Day02()
        {
            TestOneStar(new AoC2026.Workers.Day02(), GetDataPath(2), 3701);
            TestTwoStars(new AoC2026.Workers.Day02(), GetDataPath(2), 6091);
        }

        [Test]
        public void Day03()
        {
            TestOneStar(new AoC2026.Workers.Day03(), GetDataPath(3), 288);
            TestTwoStars(new AoC2026.Workers.Day03(), GetDataPath(3), 1164);
        }

        [Test]
        public void Day04()
        {
            TestOneStar(new AoC2026.Workers.Day04(), GetDataPath(4), 7754);
            TestTwoStars(new AoC2026.Workers.Day04(), GetDataPath(4), 1526);
        }

        [Test]
        public void Day05()
        {
            TestOneStar(new AoC2026.Workers.Day05(), GetDataPath(5), 24972);
            TestTwoStars(new AoC2026.Workers.Day05(), GetDataPath(5), 38828852);
        }

        [Test]
        public void Day06()
        {
            TestOneStar(new AoC2026.Workers.Day06(), GetDataPath(6), 770);

            var worker = new AoC2026.Workers.Day06()
            {
                Coord1 = new Coordinates(47, 30),
                Coord2 = new Coordinates(29, 59),
                Coord3 = new Coordinates(56, 35),
                NodeIdToLocate = 2026
            };
            TestTwoStars_String(worker, GetDataPath(6), "45,53");
        }

        [Test]
        public void Day07()
        {
            TestOneStar_String(new AoC2026.Workers.Day07(), GetDataPath(7), "14174,16656");
        }

        [Test]
        public void Day08()
        {
            TestOneStar_String(new AoC2026.Workers.Day08(), GetDataPath(8), "wmdjrpqjtwmqrptw");
        }

        [Test]
        public void DayO9()
        {
            TestOneStar(new AoC2026.Workers.Day09(), GetDataPath(9), 8028864417);
        }
    }
}
