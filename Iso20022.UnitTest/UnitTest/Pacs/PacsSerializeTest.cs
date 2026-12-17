using System.IO;
using System.Xml.Serialization;

namespace Iso20022.UnitTest.UnitTest.Pacs
{
    public class PacsSerializeTest
    {
        [Theory]
        [InlineData("./Resources/Pacs/pacs.002.001.12.xml", typeof(Iso20022.Contracts.Pacs00200112.Document))]
        [InlineData("./Resources/Pacs/pacs.002.001.16.xml", typeof(Iso20022.Contracts.Pacs00200116.Document))]
        [InlineData("./Resources/Pacs/pacs.003.001.12.xml", typeof(Iso20022.Contracts.Pacs00300112.Document))]
        [InlineData("./Resources/Pacs/pacs.004.001.15.xml", typeof(Iso20022.Contracts.Pacs00400115.Document))]
        [InlineData("./Resources/Pacs/pacs.007.001.14.xml", typeof(Iso20022.Contracts.Pacs00700114.Document))]
        [InlineData("./Resources/Pacs/pacs.008.001.14.xml", typeof(Iso20022.Contracts.Pacs00800114.Document))]
        [InlineData("./Resources/Pacs/pacs.009.001.13.xml", typeof(Iso20022.Contracts.Pacs00900113.Document))]
        [InlineData("./Resources/Pacs/pacs.010.001.06.xml", typeof(Iso20022.Contracts.Pacs01000106.Document))]
        [InlineData("./Resources/Pacs/pacs.028.001.07.xml", typeof(Iso20022.Contracts.Pacs02800107.Document))]
        [InlineData("./Resources/Pacs/pacs.029.001.02.xml", typeof(Iso20022.Contracts.Pacs02900102.Document))]
        public void DeserializeSample(string fileName, System.Type contractType)
        {
            var serializer = new XmlSerializer(contractType);
            using var file = File.OpenRead(fileName);

            Assert.NotNull(serializer.Deserialize(file));
        }
    }
}
