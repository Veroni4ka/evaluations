# Evaluations

This repository contains independent Python and .NET samples for evaluating AI agent responses and traces.

## Python samples

The Python package in `src/evaluations` contains two scripts:

- `agent_response_evaluation.py` creates a Microsoft Foundry agent, sends it a sample question, and evaluates the response with the built-in output-quality evaluator. It prints the run results and deletes the temporary agent afterward.
- `evaluation_with_traces.py` runs built-in intent-resolution and task-adherence evaluators against agent traces. By default it queries Application Insights for recent traces; it can also use server-side agent ID resolution or explicitly supplied trace IDs. It deletes the evaluation group when finished unless `--no-cleanup` is specified.

### Prerequisites and setup

- Python 3.12 or later
- A Microsoft Foundry project and model deployment
- Azure CLI sign-in (`az login`) or another credential supported by `DefaultAzureCredential`
- For the default trace-query mode, an Application Insights resource containing the agent traces

From the repository root, create and activate a virtual environment and install the sample dependencies:

```powershell
py -3.12 -m venv .venv
.\.venv\Scripts\Activate.ps1
```

```bash
python -m venv .venv
source .venv/bin/activate
```

```
python -m pip install --upgrade pip
python -m pip install "azure-ai-projects>=2.0.0" python-dotenv azure-monitor-query
```

Both scripts load settings from the process environment or a `.env` file in the current directory. Create a local `.env` file with the applicable values:

```dotenv
FOUNDRY_PROJECT_ENDPOINT=https://<account>.services.ai.azure.com/api/projects/<project>
FOUNDRY_MODEL_NAME=<model-deployment-name>

# Used by evaluation_with_traces.py
APPINSIGHTS_RESOURCE_ID=/subscriptions/<subscription>/resourceGroups/<resource-group>/providers/Microsoft.Insights/components/<resource>
AGENT_ID=<agent-id>

# Optional
FOUNDRY_AGENT_NAME=MyAgent
TRACE_LOOKBACK_HOURS=6
```

The identity used by `DefaultAzureCredential` needs access to the Foundry project and, for trace queries, permission to query the Application Insights resource. `.env` is ignored by Git; do not commit credentials.

### Run a response evaluation

```powershell
python .\src\evaluations\agent_response_evaluation.py
```

```bash
python ./src/evaluations/agent_response_evaluation.py
```

### Run a trace evaluation

Default mode queries Application Insights using `AGENT_ID` and the lookback window:

```powershell
python .\src\evaluations\evaluation_with_traces.py
```

```bash
python ./src/evaluations/evaluation_with_traces.py
```

Alternative modes and options:

```powershell
# Let the evaluation service resolve traces for an agent
python .\src\evaluations\evaluation_with_traces.py --agent-id "my-agent:1"

# Evaluate specific trace IDs
python .\src\evaluations\evaluation_with_traces.py --trace-ids abc123 def456

# Override the lookback window or maximum trace count
python .\src\evaluations\evaluation_with_traces.py --agent-id "my-agent:1" --lookback-hours 48 --max-traces 20

# Keep the evaluation group after the run
python .\src\evaluations\evaluation_with_traces.py --no-cleanup
```

The scripts read their required environment variables when they start. In particular, the trace script currently expects `FOUNDRY_PROJECT_ENDPOINT`, `FOUNDRY_MODEL_NAME`, `APPINSIGHTS_RESOURCE_ID`, and `AGENT_ID` to be set even when `--agent-id` or `--trace-ids` is used.

## .NET sample

The `dotnet-eval` project targets .NET 10 and references AgentEval and Azure.AI.OpenAI. Its console entry point (`SetupTest.cs`) first runs a basic evaluation harness check with a fake chat client, then invokes the model-backed performance sample in `PerformanceMetrics.cs`.

Install the .NET 10 SDK, then run the project from the repository root:

```powershell
dotnet run --project .\dotnet-eval\dotnet-eval.csproj
```

Equivalent Bash command:

```bash
dotnet run --project ./dotnet-eval/dotnet-eval.csproj
```

The first run restores the NuGet packages. The installation-verification check does not need model credentials. For the performance sample, add provider settings to `dotnet-eval/appsettings.Development.json` (this local file is Git-ignored). Environment variables override values from the JSON files. For example, to use Azure OpenAI:

```json
{
  "AI_INFERENCE_PROVIDER": "azure",
  "AZURE_OPENAI_ENDPOINT": "https://<resource>.openai.azure.com/",
  "AZURE_OPENAI_API_KEY": "<api-key>",
  "AZURE_OPENAI_DEPLOYMENT": "<deployment-name>"
}
```

Other supported providers and their setting names are listed in `AIConfig.cs`. The setup check still runs without provider settings; the performance sample then reports that it was skipped.

For the `foundry` provider, set `FOUNDRY_ENDPOINT`, `FOUNDRY_API_KEY`, and `FOUNDRY_MODEL` to the Foundry resource endpoint, resource key, and model deployment name. A project endpoint such as `https://<resource>.services.ai.azure.com/api/projects/<project>` is also accepted: model inference uses the resource's `/openai/v1/` API, not the project API. The deployment must support v1 chat completions. The `azure` provider continues to use the Azure OpenAI resource endpoint and Azure-specific API.

The performance sample reports latency, time to first token, token usage, and estimated cost, then applies duration and token-count assertions.
