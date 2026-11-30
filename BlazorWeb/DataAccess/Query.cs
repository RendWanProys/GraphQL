using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Newtonsoft.Json.Linq;

namespace GraphQLClient.DataAccess
{
    public class Query
    {
        private static readonly GraphQLHttpClient graphQLHttpClient;

        static Query()
        {
            var uri = new Uri("http://localhost:5135/graphql");
            var graphQLOptions = new GraphQLHttpClientOptions
            {
                EndPoint = uri
            };
            graphQLHttpClient = new GraphQLHttpClient(graphQLOptions, new NewtonsoftJsonSerializer());
        }

        public static async Task<List<T>> ExceuteQueryReturnListAsyn<T>(string graphQLQueryType, string completeQueryString, object? variables = null)
        {
            var request = new GraphQLRequest
            {
                Query = completeQueryString,
                Variables = variables
            };

            var response = await graphQLHttpClient.SendQueryAsync<JObject>(request);
            if (response.Errors != null && response.Errors.Length > 0)
            {
                throw new InvalidOperationException(string.Join("; ", response.Errors.Select(e => e.Message)));
            }

            var token = response.Data?[graphQLQueryType];
            if (token == null || token.Type == JTokenType.Null)
            {
                return new List<T>();
            }

            return token.ToObject<List<T>>() ?? new List<T>();
        }

        public static async Task<T?> ExceuteQueryAsyn<T>(string graphQLQueryType, string completeQueryString, object? variables = null)
        {
            var request = new GraphQLRequest
            {
                Query = completeQueryString,
                Variables = variables
            };

            var response = await graphQLHttpClient.SendQueryAsync<JObject>(request);
            if (response.Errors != null && response.Errors.Length > 0)
            {
                throw new InvalidOperationException(string.Join("; ", response.Errors.Select(e => e.Message)));
            }

            var token = response.Data?[graphQLQueryType];
            if (token == null || token.Type == JTokenType.Null)
            {
                return default;
            }

            return token.ToObject<T>();
        }
    }
}
