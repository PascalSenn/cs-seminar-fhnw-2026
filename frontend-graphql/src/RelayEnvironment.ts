import {
  Environment,
  Network,
  RecordSource,
  Store,
  type FetchFunction,
} from "relay-runtime";

const HTTP_ENDPOINT = "/graphql";

const fetchFn: FetchFunction = async (request, variables) => {
  console.log(
    `%c[GraphQL] Single request: ${request.name}`,
    "color: #27ae60; font-weight: bold"
  );
  const start = performance.now();

  const resp = await fetch(HTTP_ENDPOINT, {
    method: "POST",
    headers: {
      Accept:
        "application/graphql-response+json; charset=utf-8, application/json; charset=utf-8",
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      query: request.text,
      variables,
    }),
  });

  const data = await resp.json();
  const elapsed = (performance.now() - start).toFixed(0);

  console.log(
    `%c[GraphQL] Response in ${elapsed}ms (1 request, all data included)`,
    "color: #27ae60; font-weight: bold"
  );

  return data;
};

function createRelayEnvironment() {
  return new Environment({
    network: Network.create(fetchFn),
    store: new Store(new RecordSource()),
  });
}

export const RelayEnvironment = createRelayEnvironment();
