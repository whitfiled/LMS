/* PRIVATE AND PROPRIETARY SOFTWARE. Copyright (c) 2026 James Grant Whitfiled. All rights reserved. */

#pragma warning disable BL0006

using Lms.UI.Features.NavigationHeader;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Xunit;

namespace Ui.Tests;

public sealed class NavigationTrayInteractionTests
{
    [Fact]
    public async Task Switching_trays_and_closing_them_keeps_only_one_tray_open()
    {
        using var services = new ServiceCollection().AddLogging()
            .AddSingleton<NavigationManager>(new TestNavigationManager())
            .AddSingleton<IJSRuntime, TestJavaScript>()
            .BuildServiceProvider();

        await using var renderer = new InteractionRenderer(services, services.GetRequiredService<ILoggerFactory>(), services.GetRequiredService<IJSRuntime>());

        await renderer.Dispatcher.InvokeAsync(async () =>
        {
            await renderer.RenderAsync();
            await renderer.ClickAsync("Courses");
            Assert.Contains("Courses is not available yet.", renderer.Text());

            await renderer.ClickAsync("History");
            Assert.Contains("History is not available yet.", renderer.Text());
            Assert.DoesNotContain("Courses is not available yet.", renderer.Text());

            await renderer.ClickAsync("History");
            Assert.DoesNotContain("History is not available yet.", renderer.Text());

            await renderer.ClickAsync("Account");
            Assert.Contains("Sign out", renderer.Text());
            await renderer.PressEscapeAsync();
            Assert.DoesNotContain("Sign out", renderer.Text());
        });
    }

    private sealed class InteractionRenderer(IServiceProvider services, ILoggerFactory loggerFactory, IJSRuntime javascript) : Renderer(services, loggerFactory)
    {
        private int rootId;

        public override Dispatcher Dispatcher { get; } = Dispatcher.CreateDefault();

        public async Task RenderAsync()
        {
            ElementReferenceContext = new WebElementReferenceContext(javascript);
            rootId = AssignRootComponentId(InstantiateComponent(typeof(SideNav)));
            var parameters = ParameterView.FromDictionary(new Dictionary<string, object?> { [nameof(SideNav.DisplayName)] = "James Grant" });
            await RenderRootComponentAsync(rootId, parameters);
        }

        public Task ClickAsync(string label) => DispatchEventAsync(FindButton(label), null, new MouseEventArgs());

        public Task PressEscapeAsync()
        {
            var eventId = Frames(rootId).First(frame => frame.FrameType == RenderTreeFrameType.Attribute && frame.AttributeName == "onkeydown").AttributeEventHandlerId;
            return DispatchEventAsync(eventId, null, new KeyboardEventArgs { Key = "Escape" });
        }

        public string Text() => string.Concat(AllFrames(rootId).Where(frame => frame.FrameType == RenderTreeFrameType.Text).Select(frame => frame.TextContent));

        private ulong FindButton(string label)
        {
            foreach (var componentId in ComponentIds(rootId))
            {
                var frames = Frames(componentId).ToArray();

                for (var index = 0; index < frames.Length; index++)
                {
                    var frame = frames[index];

                    if (frame.FrameType != RenderTreeFrameType.Element || frame.ElementName != "button")
                        continue;

                    var children = frames.Skip(index + 1).Take(frame.ElementSubtreeLength - 1).ToArray();

                    if (children.Any(child => child.FrameType == RenderTreeFrameType.Text && child.TextContent == label ||
                                              child.FrameType == RenderTreeFrameType.Markup && child.MarkupContent.Contains($">{label}<", StringComparison.Ordinal)))
                        return children.First(child => child.FrameType == RenderTreeFrameType.Attribute && child.AttributeName == "onclick").AttributeEventHandlerId;
                }
            }

            throw new InvalidOperationException($"Button '{label}' was not found.");
        }

        private IEnumerable<int> ComponentIds(int componentId)
        {
            yield return componentId;

            foreach (var frame in Frames(componentId).Where(frame => frame.FrameType == RenderTreeFrameType.Component))
            {
                foreach (var childId in ComponentIds(frame.ComponentId))
                    yield return childId;
            }
        }

        private IEnumerable<RenderTreeFrame> AllFrames(int componentId) => ComponentIds(componentId).SelectMany(Frames);

        private IEnumerable<RenderTreeFrame> Frames(int componentId)
        {
            var frames = GetCurrentRenderTreeFrames(componentId);
            return frames.Array.Take(frames.Count);
        }

        protected override Task UpdateDisplayAsync(in RenderBatch renderBatch) => Task.CompletedTask;

        protected override void HandleException(Exception exception) => throw exception;
    }

    private sealed class TestNavigationManager : NavigationManager
    {
        public TestNavigationManager() => Initialize("https://localhost/", "https://localhost/");

        protected override void NavigateToCore(string uri, bool forceLoad) => throw new NotSupportedException();
    }

    private sealed class TestJavaScript : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => ValueTask.FromResult(default(TValue)!);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) => ValueTask.FromResult(default(TValue)!);
    }
}
