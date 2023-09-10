using System.Web;
using System.Web.Optimization;

namespace Solaris.Web
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {


            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            // dropZone 
            bundles.Add(new ScriptBundle("~/plugins/dropZone").Include(
                      "~/Scripts/plugins/dropzone/dropzone.js"));



            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));

            // dropZone styles
            bundles.Add(new StyleBundle("~/Content/plugins/dropzone/dropZoneStyles").Include(
                      "~/Content/plugins/dropzone/basic.css",
                      "~/Content/plugins/dropzone/dropzone.css"));

            //chartjs
            bundles.Add(new ScriptBundle("~/plugins/chartjs").Include(
                      "~/Scripts/plugins/chartjs/Chart.min.js"));

            //toasr
            bundles.Add(new StyleBundle("~/Content/plugins/toastr/toastrStyles").Include(
                      "~/Content/plugins/toastr/toastr.min.css"));

            bundles.Add(new ScriptBundle("~/plugins/toastr").Include(
                      "~/Scripts/plugins/toastr/toastr.min.js"));

            //Datetimepicker
            bundles.Add(new StyleBundle("~/Content/plugins/JqueryDatetimePicker/JqueryDatetimePickerStyles").Include(
                      "~/Content/plugins/JqueryDatetimePicker/jquery.datetimepicker.min.css"));

            bundles.Add(new ScriptBundle("~/plugins/JqueryDatetimePicker").Include(
                      "~/Scripts/plugins/JqueryDatetimePicker/jquery.datetimepicker.js"));

            //Colorpicker
            bundles.Add(new StyleBundle("~/Content/plugins/Colorpicker/ColorpickerStyles").Include(
                      "~/Content/plugins/Colorpicker/colorpicker.css"));

            bundles.Add(new ScriptBundle("~/plugins/Colorpicker").Include(
                      "~/Scripts/plugins/Colorpicker/colorpicker.js"));

            //jquery steps
            bundles.Add(new StyleBundle("~/Content/plugins/steps/jquerysteps").Include(
                      "~/Content/plugins/steps/jquery.steps.css"));

            bundles.Add(new ScriptBundle("~/plugins/steps").Include(
                      "~/Scripts/plugins/steps/jquery.steps.min.js"));

            //iCheck
            bundles.Add(new StyleBundle("~/Content/plugins/iCheck/ichecks").Include(
                      "~/Content/plugins/iCheck/custom.css"));

            bundles.Add(new ScriptBundle("~/plugins/iCheck").Include(
                      "~/Scripts/plugins/iCheck/icheck.min.js"));

            //Components
            bundles.Add(new StyleBundle("~/Content/plugins/Component/Components").Include(
                      "~/Content/plugins/Component/component.css"));

            bundles.Add(new ScriptBundle("~/plugins/Component").Include(
                      "~/Scripts/plugins/Component/gnmenu.js")
                      .Include(
                      "~/Scripts/plugins/Component/classie.js"));

            // session-timeout
            bundles.Add(new ScriptBundle("~/plugins/sessiontimeout").Include(
                      "~/Scripts/plugins/session-timeout/bootstrap-session-timeout.js"));

        }
    }
}
