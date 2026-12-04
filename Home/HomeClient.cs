using System;
using System.IO;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;

namespace Prunel
{
    /// <summary>
    /// Talks to "Maison", the small home-control service that runs on this computer (a separate
    /// project, in Python): it is the only one that speaks to the smart plugs, bulbs and 3D
    /// printers. Prunel only asks it, over HTTP on 127.0.0.1 (never the network): see HomeMode.
    ///
    /// The address is fixed: http://127.0.0.1:8765, this computer only. Maison answers in
    /// JSON:
    ///   GET  /etat                          → the state of all the devices and printers;
    ///   POST /appareils/{slug}/{order}      → an order ("basculer" = switch, "luminosite",
    ///                                          "couleur"), with {"valeur": …, "confirme": true};
    ///   POST /imprimantes/{slug}/etat       → the status of a printer, as a sentence.
    /// Every POST carries the header "X-Maison: 1" (Maison refuses a POST without it: a web page
    /// cannot send it, so a web page cannot switch a plug).
    ///
    /// The JSON names are those of Maison (French): they are the API, not user texts. The
    /// sentences Maison answers ("reponse", "confirmation") are shown as they are: Maison speaks
    /// French only.
    ///
    /// Maison not started, or too slow: the methods return null, never throw.
    /// Nothing typed nor any gaze data goes through here.
    /// </summary>
    internal static class HomeClient
    {
        /// <summary>The address of Maison: this computer only.</summary>
        public const string BaseUrl = "http://127.0.0.1:8765";

        // One HttpClient for the whole program (the recommended use). A bulb may take 1 to 2 s
        // to answer: 8 s at most, as in Vocea.
        private static readonly HttpClient Client = CreateClient();

        private static HttpClient CreateClient()
        {
            // No proxy: the address is local, a system proxy must not see it.
            HttpClientHandler handler = new HttpClientHandler();
            handler.UseProxy = false;
            HttpClient client = new HttpClient(handler);
            client.Timeout = TimeSpan.FromSeconds(8);
            return client;
        }

        /// <summary>The state of all the devices, or null if Maison does not answer.</summary>
        public static async Task<HomeState> GetStateAsync()
        {
            try
            {
                using (HttpResponseMessage response = await Client.GetAsync(BaseUrl + "/etat"))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        return null;
                    }
                    byte[] body = await response.Content.ReadAsByteArrayAsync();
                    return Read<HomeState>(body);
                }
            }
            catch (Exception e)
            {
                // HttpRequestException (Maison not started), TaskCanceledException (too slow),
                // SerializationException (unexpected answer).
                App.LogDetail("Maison: no state (" + e.GetType().Name + ")");
                return null;
            }
        }

        /// <summary>
        /// Sends an order to a device. valueJson: the JSON value ("50", "\"jaune\"") or null.
        /// confirmed: true to answer "Yes" to the question Maison asked first. Returns the
        /// answer, or null if Maison does not answer.
        /// </summary>
        public static Task<HomeReply> SendAsync(string slug, string order, string valueJson, bool confirmed)
        {
            string body = "{\"valeur\":" + (valueJson ?? "null")
                        + (confirmed ? ",\"confirme\":true" : "") + "}";
            return PostAsync("/appareils/" + Uri.EscapeDataString(slug) + "/" + order, body);
        }

        /// <summary>The status of a printer, as a sentence, or null if Maison does not answer.</summary>
        public static Task<HomeReply> PrinterStatusAsync(string slug)
        {
            return PostAsync("/imprimantes/" + Uri.EscapeDataString(slug) + "/etat", "{}");
        }

        private static async Task<HomeReply> PostAsync(string path, string json)
        {
            try
            {
                using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, BaseUrl + path))
                {
                    request.Headers.Add("X-Maison", "1");
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    using (HttpResponseMessage response = await Client.SendAsync(request))
                    {
                        byte[] body = await response.Content.ReadAsByteArrayAsync();
                        return Read<HomeReply>(body);
                    }
                }
            }
            catch (Exception e)
            {
                App.LogDetail("Maison: no answer (" + e.GetType().Name + ")");
                return null;
            }
        }

        private static T Read<T>(byte[] json)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(T));
            using (MemoryStream stream = new MemoryStream(json))
            {
                return (T)serializer.ReadObject(stream);
            }
        }
    }

    /// <summary>The answer of GET /etat. Unknown JSON members are ignored.</summary>
    [DataContract]
    internal sealed class HomeState
    {
        [DataMember(Name = "appareils")]
        public HomeDevice[] Devices { get; set; }

        [DataMember(Name = "imprimantes")]
        public HomePrinter[] Printers { get; set; }
    }

    /// <summary>A plug or a bulb, as Maison describes it.</summary>
    [DataContract]
    internal sealed class HomeDevice
    {
        [DataMember(Name = "nom")] public string Name { get; set; }
        [DataMember(Name = "slug")] public string Slug { get; set; }
        /// <summary>"prise" (plug) or "ampoule" (bulb).</summary>
        [DataMember(Name = "type")] public string Kind { get; set; }
        /// <summary>"aucune", "si_consomme", "confirmer" or "interdit" (never switched off).</summary>
        [DataMember(Name = "protection")] public string Protection { get; set; }
        [DataMember(Name = "en_ligne")] public bool? Online { get; set; }
        [DataMember(Name = "allume")] public bool? On { get; set; }
        /// <summary>Power in watts; null for a plug that does not measure it.</summary>
        [DataMember(Name = "puissance_w")] public double? Watts { get; set; }
        /// <summary>Bulb: brightness in % (the last one known, even when off).</summary>
        [DataMember(Name = "luminosite")] public double? Brightness { get; set; }

        public bool IsBulb
        {
            get { return Kind == "ampoule"; }
        }

        /// <summary>True for the plug that must never be switched off (Maison refuses anyway).</summary>
        public bool Forbidden
        {
            get { return Protection == "interdit"; }
        }
    }

    /// <summary>A 3D printer, as Maison describes it.</summary>
    [DataContract]
    internal sealed class HomePrinter
    {
        [DataMember(Name = "nom")] public string Name { get; set; }
        [DataMember(Name = "slug")] public string Slug { get; set; }
        /// <summary>null when the printer cannot be asked (no network).</summary>
        [DataMember(Name = "en_ligne")] public bool? Online { get; set; }
        [DataMember(Name = "en_impression")] public bool? Printing { get; set; }
        [DataMember(Name = "progression")] public double? Progress { get; set; }
    }

    /// <summary>The answer to an order.</summary>
    [DataContract]
    internal sealed class HomeReply
    {
        [DataMember(Name = "ok")] public bool Ok { get; set; }
        /// <summary>The sentence to show ("Lampe allumée.").</summary>
        [DataMember(Name = "reponse")] public string Text { get; set; }
        /// <summary>A question to ask (Yes / No) before acting, or null.</summary>
        [DataMember(Name = "confirmation")] public string Question { get; set; }
    }
}
