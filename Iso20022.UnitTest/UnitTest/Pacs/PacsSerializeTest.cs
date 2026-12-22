using System.IO;
using System.Xml.Serialization;

namespace Iso20022.UnitTest.UnitTest.Pacs
{
    public class PacsSerializeTest
    {
        [Theory]
        [InlineData("./Resources/Pacs/pacs.002.001.12.xml")]
        public void Pacs00200112(string fileName)
        {
            var serializer = new XmlSerializer(typeof(Iso20022.Contracts.Pacs00200112.Document));
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }

        [Theory]
        [InlineData("./Resources/Pacs/pacs.002.001.16.xml")]
        public void Pacs00200116(string fileName)
        {
            var serializer = new XmlSerializer(typeof(Iso20022.Contracts.Pacs00200116.Document));
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }

        [Theory]
        [InlineData("./Resources/Pacs/pacs.003.001.12.xml")]
        public void Pacs00300112(string fileName)
        {
            var serializer = new XmlSerializer(typeof(Iso20022.Contracts.Pacs00300112.Document));
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }

        [Theory]
        [InlineData("./Resources/Pacs/pacs.004.001.15.xml")]
        public void Pacs00400115(string fileName)
        {
            var serializer = new XmlSerializer(typeof(Iso20022.Contracts.Pacs00400115.Document));
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }

        [Theory]
        [InlineData("./Resources/Pacs/pacs.007.001.14.xml")]
        public void Pacs00700114(string fileName)
        {
            var serializer = new XmlSerializer(typeof(Iso20022.Contracts.Pacs00700114.Document));
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }

        [Theory]
        [InlineData("./Resources/Pacs/pacs.008.001.14.xml")]
        public void Pacs00800114(string fileName)
        {
            var serializer = new XmlSerializer(typeof(Iso20022.Contracts.Pacs00800114.Document));
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }

        [Theory]
        [InlineData("./Resources/Pacs/pacs.009.001.13.xml")]
        public void Pacs00900113(string fileName)
        {
            var serializer = new XmlSerializer(typeof(Iso20022.Contracts.Pacs00900113.Document));
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }

        [Theory]
        [InlineData("./Resources/Pacs/pacs.010.001.06.xml")]
        public void Pacs01000106(string fileName)
        {
            var serializer = new XmlSerializer(typeof(Iso20022.Contracts.Pacs01000106.Document));
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }

        [Theory]
        [InlineData("./Resources/Pacs/pacs.028.001.07.xml")]
        public void Pacs02800107(string fileName)
        {
            var serializer = new XmlSerializer(typeof(Iso20022.Contracts.Pacs02800107.Document));
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }

        [Theory]
        [InlineData("./Resources/Pacs/pacs.029.001.02.xml")]
        public void Pacs02900102(string fileName)
        {
            var serializer = new XmlSerializer(typeof(Iso20022.Contracts.Pacs02900102.Document));
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }
    }
}
