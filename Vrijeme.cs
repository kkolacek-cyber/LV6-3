using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace VrijemeApp {
  public class Vrijeme {
    public Vrijeme() {
      // TODO: rukovanje s iznimkama
      podaci = DohvatiPodatke();
    }

    public List<VrijemePodatak> DohvatiPodatke() {
      XmlDocument vrijeme = new XmlDocument();
      vrijeme.Load("http://vrijeme.hr/hrvatska_n.xml");

      List<VrijemePodatak> podaci = new List<VrijemePodatak>();

      XmlNodeList gradovi = vrijeme.GetElementsByTagName("Grad");
      foreach (XmlNode grad in gradovi) {
        podaci.Add(new VrijemePodatak(
            grad["GradIme"].InnerText,
            grad["Podatci"]["Temp"].InnerText,
            grad["Podatci"]["Vlaga"].InnerText,
            grad["Podatci"]["Tlak"].InnerText
        ));
      }
      return podaci;
    }

    public IEnumerable<string> DohvatiGradove() {
            return
                from podatak in podaci
                orderby podatak.Grad
                select podatak.Grad;
    }

    public VrijemePodatak DohvatiPodatkeZaGrad(string grad) {
      // TODO:
      return(from podatak in podaci
             where podatak.Grad == grad
             select podatak).First();
    }

    public IEnumerable<VrijemePodatak> DohvatiNajtoplijeGradove(int kolicina) {
            return podaci
                .OrderByDescending(p => p.Temperatura)
                .Take(kolicina);
        }

    public IEnumerable<VrijemePodatak> DohvatiNajhladnijeGradove(int kolicina) {
            return podaci
                .OrderBy(p => p.Temperatura)
                .Take(kolicina);
        }

    private List<VrijemePodatak>? podaci;
  }
}
