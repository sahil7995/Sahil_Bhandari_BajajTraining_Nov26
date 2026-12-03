using System.Web.Mvc;

namespace Carts {
    public class AreaRegistration : AreaRegistration {
        public override string AreaName {
            get {
                return "Carts";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) {
            context.MapArea("Carts", "carts");
        }
    }
}