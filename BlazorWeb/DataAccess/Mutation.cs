using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Newtonsoft.Json.Linq;

namespace GraphQLClient.DataAccess
{
    public class Mutation
    {
        private static readonly GraphQLHttpClient graphQLHttpClient;

        static Mutation()
        {
            var uri = new Uri("http://localhost:5135/graphql");
            var graphQLOptions = new GraphQLHttpClientOptions
            {
                EndPoint = uri
            };
            graphQLHttpClient = new GraphQLHttpClient(graphQLOptions, new NewtonsoftJsonSerializer());
        }

        public static async Task<T?> ExceuteMutationAsyn<T>(string graphQLQueryType, string completeQueryString, object? variables = null)
        {
            var request = new GraphQLRequest
            {
                Query = completeQueryString,
                Variables = variables
            };

            var response = await graphQLHttpClient.SendMutationAsync<JObject>(request);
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
