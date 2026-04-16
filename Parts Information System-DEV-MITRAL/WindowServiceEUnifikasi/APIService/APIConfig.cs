using System;

namespace WindowServiceEUnifikasi.APIService
{
    public class APIConfig
    {
        public static readonly string BASE_URL = "http://tuhov028.tu.tmt.co.id/";
        public static readonly string EndpointLogin = "oauth/token";
        public static readonly string EndpointLogout = "api/logout";
        public static readonly string EndpointReportPisah = "api/ebupot/bp23/report/pisah";
        public static readonly string EndpointDaftarSpt = "api/eunifikasi/spt";

        public static readonly string EndpointSptDn = "api/eunifikasi/bp/dn";
        public static readonly string EndpointSptLn = "api/eunifikasi/bp/ln";


        public static readonly string EndpointSptDnxls = "api/eunifikasi/bp/dn/export?category=xls";
        public static readonly string EndpointSptLnxls = "api/eunifikasi/bp/ln/export?category=xls";
        public static readonly string EndpointBupotDetail = "api/ebupot/bp23";

        public static readonly string EndpointBupotDetail26 = "api/ebupot/bp26";

        public static readonly string pathexcel = AppDomain.CurrentDomain.BaseDirectory;
    }
}
