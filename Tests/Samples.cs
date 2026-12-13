using AoCTools.Frame.TwoDimensions;
using AoCTools.Loggers;
using AoCTools.Workers;
using NUnit.Framework;
using System.IO;

namespace AoC2026_Tests
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    public class Samples
    {
        private string GetSamplePath(int day, string append = "")
        {
            return Path.Combine(TestContext.CurrentContext.TestDirectory, "Data", "Samples", $"{day:00}{append}.txt");
        }

        private void TestOneStar(IWorker worker, string dataPath, long expectedResult)
        {
            var work = worker.WorkOneStar(dataPath, SeverityLevel.Never);
            Assert.That(work, Is.EqualTo(expectedResult), $"One Star returned {work}, expected {expectedResult}.");
        }

        private void TestOneStar_String(IWorker worker, string dataPath, string expectedResult)
        {
            var work = worker.WorkOneStar_String(dataPath, SeverityLevel.Never);
            Assert.That(work, Is.EqualTo(expectedResult), $"One Star returned {work}, expected {expectedResult}.");
        }

        private void TestTwoStars(IWorker worker, string dataPath, long expectedResult)
        {
            var work = worker.WorkTwoStars(dataPath, SeverityLevel.Never);
            Assert.That(work, Is.EqualTo(expectedResult), $"Two Stars returned {work}, expected {expectedResult}.");
        }

        private void TestTwoStars_String(IWorker worker, string dataPath, string expectedResult)
        {
            var work = worker.WorkTwoStars_String(dataPath, SeverityLevel.Never);
            Assert.That(work, Is.EqualTo(expectedResult), $"Two Stars returned {work}, expected {expectedResult}.");
        }

        [Test]
        public void Sample01()
        {
            TestOneStar(new AoC2026.Workers.Day01(), GetSamplePath(1), 186276);
            TestTwoStars(new AoC2026.Workers.Day01(), GetSamplePath(1), 193050);
        }

        [Test]
        public void Sample02()
        {
            TestOneStar(new AoC2026.Workers.Day02(), GetSamplePath(2), 16);
            TestOneStar(new AoC2026.Workers.Day02(), GetSamplePath(2, "a"), 11);
            TestOneStar(new AoC2026.Workers.Day02(), GetSamplePath(2, "b"), 30);
            TestOneStar(new AoC2026.Workers.Day02(), GetSamplePath(2, "c"), 35);
            TestTwoStars(new AoC2026.Workers.Day02(), GetSamplePath(2, "d"), 32);
            TestTwoStars(new AoC2026.Workers.Day02(), GetSamplePath(2, "e"), 33);
            TestTwoStars(new AoC2026.Workers.Day02(), GetSamplePath(2, "f"), 55);
            TestTwoStars(new AoC2026.Workers.Day02(), GetSamplePath(2, "g"), 103);
        }

        [Test]
        public void Sample03()
        {
            TestOneStar(new AoC2026.Workers.Day03(), GetSamplePath(3, "a"), 1);
            TestOneStar(new AoC2026.Workers.Day03(), GetSamplePath(3, "b"), 1);
            TestOneStar(new AoC2026.Workers.Day03(), GetSamplePath(3, "c"), 2);
            TestOneStar(new AoC2026.Workers.Day03(), GetSamplePath(3, "d"), 5);
            TestOneStar(new AoC2026.Workers.Day03(), GetSamplePath(3, "e"), 30);
            TestTwoStars(new AoC2026.Workers.Day03(), GetSamplePath(3, "g"), 1);
            TestTwoStars(new AoC2026.Workers.Day03(), GetSamplePath(3, "d"), 6);
            TestTwoStars(new AoC2026.Workers.Day03(), GetSamplePath(3, "f"), 196);
        }

        [Test]
        public void Sample04()
        {
            TestOneStar(new AoC2026.Workers.Day04(), GetSamplePath(4), 16);
            TestTwoStars(new AoC2026.Workers.Day04(), GetSamplePath(4, "b"), 16);
        }

        [Test]
        public void Sample05()
        {
            TestOneStar(new AoC2026.Workers.Day05(), GetSamplePath(5), 4268);
            TestTwoStars(new AoC2026.Workers.Day05(), GetSamplePath(5), 35332647);
        }

        [Test]
        public void Sample06()
        {
            TestOneStar(new AoC2026.Workers.Day06(), GetSamplePath(6), 6);
            TestOneStar(new AoC2026.Workers.Day06(), GetSamplePath(6, "b"), 13);

            var worker = new AoC2026.Workers.Day06()
            {
                Coord1 = new Coordinates(11, 20),
                Coord2 = new Coordinates(10, 22),
                Coord3 = new Coordinates(12, 20),
                NodeIdToLocate = 7
            };
            TestTwoStars_String(worker, GetSamplePath(6), "12,22");
        }

        [Test]
        public void Sample07()
        {
            TestOneStar_String(new AoC2026.Workers.Day07(), GetSamplePath(7), "10185,13797");
        }

        [Test]
        public void Sample08()
        {
            TestOneStar_String(new AoC2026.Workers.Day08(), GetSamplePath(8), "dceacbed");
            //TestTwoStars_String(new AoC2026.Workers.Day08(), GetSamplePath(8), "edebcaac");
        }

        [Test]
        public void Sample09()
        {
            TestOneStar(new AoC2026.Workers.Day09(), GetSamplePath(9, "a"), 290521);
            TestOneStar(new AoC2026.Workers.Day09(), GetSamplePath(9, "b"), 50104);
            TestOneStar(new AoC2026.Workers.Day09(), GetSamplePath(9, "c"), 1853455);
        }
    }
}
