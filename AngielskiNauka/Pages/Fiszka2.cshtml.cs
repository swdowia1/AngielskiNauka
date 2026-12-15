using AngielskiNauka.ModelApi;
using AngielskiNauka.Unit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AngielskiNauka.Pages
{
    public class Fiszka2Model : PageModel
    {
        public List<Slowo> List;
        public int poziom;
        AngService _service;

        public Fiszka2Model(AngService service)
        {
            _service = service;
        }

        public void OnGet(int id = 1)
        {
            poziom = id;

            List = _service.DaneNauka(id, null).Select(
                (j, index) => new Slowo()
                {
                    Id = index + 1,
                    Pol = j.Pol,
                    Ang = j.Ang,
                    Postep = j.Stan,
                }).ToList();


        }
    }


}
