namespace CheckersTest
{
    public class Tests
    {

        Checkers.Form1 cc;


        [SetUp]
        public void Setup()
        {
            cc = new Checkers.form1();
        }

        [Test]
        public void BoardCorrect()
        {
            s = cc.Form1_load("top" = 2);

            Assert.That(s, Is.EqualTo(2));


        }

        [Test]
        public void BoardCorrect2()
        {
            s = cc.Form1_load("left" = 2);

            Assert.That(s, Is.EqualTo(2));

        }


        
    }
}
