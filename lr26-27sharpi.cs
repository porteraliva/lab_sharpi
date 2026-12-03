using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace laba26_27sharpi
{
    class Number
    {
        public string num { get; set; }
    }
    class Program
    {
        static void Main(string[] args)
        {
            XmlDocument xDoc = new XmlDocument();
            xDoc.Load(@"XMLFile1.xml");

            XmlElement xRoot = xDoc.DocumentElement;
            XmlElement Elem = xDoc.CreateElement("number");
            XmlAttribute NumberAttr = xDoc.CreateAttribute("num");

            if (double.TryParse(Console.ReadLine(), out double x))
            {
                XmlText Value = xDoc.CreateTextNode(x.ToString());

                NumberAttr.AppendChild(Value);
                Elem.Attributes.Append(NumberAttr);
                xRoot?.AppendChild(Elem);
                xDoc.Save(@"XMLFile1.xml");
            }
            Console.WriteLine();
            foreach (XmlElement xnode in xRoot)
            {
                XmlNode attr = xnode.Attributes.GetNamedItem("num");
                Console.WriteLine(attr?.Value);
            }
            Console.ReadLine();
        }
    }
}
