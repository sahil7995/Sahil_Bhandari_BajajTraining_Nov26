// using MH=Asia.India.Maharashtra.Pune; // namespace aliasing
using Asia.India.Maharashtra.Pune;
namespace NamespaceExamples
{
  
internal class Program
{
    static void Main(string[] args)
    {
            Baramati baramati = new();
    }
}
}

namespace Asia
{
    namespace India
    {
        namespace Maharashtra
        {
            namespace Pune
            {
                public class Baramati
                {

                }
            }
        }
        namespace AndhraPradesh
        {
            namespace Pune
            {
                public class Baramati
                {

                }
            }
        }
    }
}