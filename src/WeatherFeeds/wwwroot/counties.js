// Built-in coverage area: the Memphis DMA, used until a different region is chosen (Settings -> Coverage area).
// Also read by WeatherFeeds.exe --collect when no region.json is configured: it parses the JSON after the '=' below.
// lat/lon is the county seat; "radar" is the NWS radar for the county; "id" is its NWS county zone.
const DEFAULT_REGION = {
  "name": "Memphis DMA",
  "office": "MEG",
  "radars": ["KNQA", "KGWX", "KLZK", "KPAH"],
  "counties": [
    {"id":"TNC157", "st":"TN", "name":"Shelby", "fips":"047157", "seat":"Memphis", "lat":35.1495, "lon":-90.0490, "radar":"KNQA"},
    {"id":"TNC047", "st":"TN", "name":"Fayette", "fips":"047047", "seat":"Somerville", "lat":35.2437, "lon":-89.3501, "radar":"KNQA"},
    {"id":"TNC167", "st":"TN", "name":"Tipton", "fips":"047167", "seat":"Covington", "lat":35.5642, "lon":-89.6465, "radar":"KNQA"},
    {"id":"TNC097", "st":"TN", "name":"Lauderdale", "fips":"047097", "seat":"Ripley", "lat":35.7454, "lon":-89.5298, "radar":"KNQA"},
    {"id":"TNC075", "st":"TN", "name":"Haywood", "fips":"047075", "seat":"Brownsville", "lat":35.5939, "lon":-89.2623, "radar":"KNQA"},
    {"id":"TNC033", "st":"TN", "name":"Crockett", "fips":"047033", "seat":"Alamo", "lat":35.7848, "lon":-89.1173, "radar":"KNQA"},
    {"id":"TNC045", "st":"TN", "name":"Dyer", "fips":"047045", "seat":"Dyersburg", "lat":36.0345, "lon":-89.3856, "radar":"KNQA"},
    {"id":"TNC069", "st":"TN", "name":"Hardeman", "fips":"047069", "seat":"Bolivar", "lat":35.2562, "lon":-88.9878, "radar":"KNQA"},
    {"id":"TNC109", "st":"TN", "name":"McNairy", "fips":"047109", "seat":"Selmer", "lat":35.1701, "lon":-88.5923, "radar":"KNQA"},
    {"id":"ARC035", "st":"AR", "name":"Crittenden", "fips":"005035", "seat":"Marion", "lat":35.2145, "lon":-90.1965, "radar":"KNQA"},
    {"id":"ARC037", "st":"AR", "name":"Cross", "fips":"005037", "seat":"Wynne", "lat":35.2245, "lon":-90.7868, "radar":"KNQA"},
    {"id":"ARC077", "st":"AR", "name":"Lee", "fips":"005077", "seat":"Marianna", "lat":34.7737, "lon":-90.7576, "radar":"KNQA"},
    {"id":"ARC093", "st":"AR", "name":"Mississippi", "fips":"005093", "seat":"Blytheville", "lat":35.9273, "lon":-89.9190, "radar":"KNQA"},
    {"id":"ARC107", "st":"AR", "name":"Phillips", "fips":"005107", "seat":"Helena-West Helena", "lat":34.5296, "lon":-90.5918, "radar":"KNQA"},
    {"id":"ARC111", "st":"AR", "name":"Poinsett", "fips":"005111", "seat":"Harrisburg", "lat":35.5634, "lon":-90.7168, "radar":"KNQA"},
    {"id":"ARC123", "st":"AR", "name":"St. Francis", "fips":"005123", "seat":"Forrest City", "lat":35.0081, "lon":-90.7898, "radar":"KNQA"},
    {"id":"MSC033", "st":"MS", "name":"DeSoto", "fips":"028033", "seat":"Hernando", "lat":34.8240, "lon":-89.9937, "radar":"KNQA"},
    {"id":"MSC093", "st":"MS", "name":"Marshall", "fips":"028093", "seat":"Holly Springs", "lat":34.7676, "lon":-89.4487, "radar":"KNQA"},
    {"id":"MSC137", "st":"MS", "name":"Tate", "fips":"028137", "seat":"Senatobia", "lat":34.6176, "lon":-89.9687, "radar":"KNQA"},
    {"id":"MSC143", "st":"MS", "name":"Tunica", "fips":"028143", "seat":"Tunica", "lat":34.6862, "lon":-90.3826, "radar":"KNQA"},
    {"id":"MSC009", "st":"MS", "name":"Benton", "fips":"028009", "seat":"Ashland", "lat":34.8326, "lon":-89.1759, "radar":"KNQA"},
    {"id":"MSC139", "st":"MS", "name":"Tippah", "fips":"028139", "seat":"Ripley", "lat":34.7298, "lon":-88.9509, "radar":"KNQA"},
    {"id":"MSC003", "st":"MS", "name":"Alcorn", "fips":"028003", "seat":"Corinth", "lat":34.9343, "lon":-88.5223, "radar":"KGWX"},
    {"id":"MSC107", "st":"MS", "name":"Panola", "fips":"028107", "seat":"Batesville", "lat":34.3115, "lon":-89.9440, "radar":"KNQA"},
    {"id":"MSC071", "st":"MS", "name":"Lafayette", "fips":"028071", "seat":"Oxford", "lat":34.3665, "lon":-89.5192, "radar":"KNQA"},
    {"id":"MSC027", "st":"MS", "name":"Coahoma", "fips":"028027", "seat":"Clarksdale", "lat":34.2001, "lon":-90.5709, "radar":"KNQA"},
    {"id":"MSC119", "st":"MS", "name":"Quitman", "fips":"028119", "seat":"Marks", "lat":34.2568, "lon":-90.2723, "radar":"KNQA"}
  ]
};
