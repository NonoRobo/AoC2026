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

        private void TestOneStar(IWorker worker, string dataPath, string expectedResult)
        {
            var work = worker.WorkOneStar_String(dataPath, SeverityLevel.Never);
            Assert.That(work, Is.EqualTo(expectedResult), $"One Star returned {work}, expected {expectedResult}.");
        }

        private void TestTwoStars(IWorker worker, string dataPath, long expectedResult)
        {
            var work = worker.WorkTwoStars(dataPath, SeverityLevel.Never);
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
    }
}
