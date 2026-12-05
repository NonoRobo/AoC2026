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

        private void TestOneStar(IWorker worker, string dataPath, string expectedResult)
        {
            var work = worker.WorkOneStar_String(dataPath, SeverityLevel.Never);
            Assert.That(work, Is.EqualTo(expectedResult), $"One Star returned {work}, expected {expectedResult}.");
        }

        private void TestTwoStars(IWorker worker, string dataPath, long expectedResult, SeverityLevel logLevel = SeverityLevel.Always)
        {
            var work = worker.WorkTwoStars(dataPath, logLevel);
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
    }
}
