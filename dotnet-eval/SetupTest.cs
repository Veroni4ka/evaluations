using AgentEval.MAF;
using AgentEval.Models;
using ConfigurationLoader = AgentEval.Samples.SampleConfiguration;
using PerformanceMetricsSample = AgentEval.Samples.PerformanceMetrics;
using AgentEval.Testing;        // FakeChatClient
using Microsoft.Extensions.AI;
using Microsoft.Agents.AI;       // ChatClientAgent

ConfigurationLoader.Initialize();

// 1. Create a evaluation harness
var harness = new MAFEvaluationHarness(verbose: true);

// 2. Create a mock agent for testing
// (In real usage, wrap your actual agent with MAFAgentAdapter)
var mockClient = new FakeChatClient("Hello! How can I help you today?");
var agent = new ChatClientAgent(mockClient, new ChatClientAgentOptions { Name = "TestAgent" });
var adapter = new MAFAgentAdapter(agent);

// 3. Define a simple test case
var testCase = new TestCase
{
    Name = "Installation Verification",
    Input = "Hello!",
    ExpectedOutputContains = "Hello"  // Verify response contains greeting
};

// 4. Run the test
var result = await harness.RunEvaluationAsync(adapter, testCase);

// 5. Check results
Console.WriteLine($"✅ AgentEval installed successfully!");
Console.WriteLine($"   Test: {testCase.Name}");
Console.WriteLine($"   Passed: {result.Passed}");
Console.WriteLine($"   Score: {result.Score}/100");

await PerformanceMetricsSample.RunAsync();
