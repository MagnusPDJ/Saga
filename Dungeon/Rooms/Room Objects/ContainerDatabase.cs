using Saga.Assets;
using System.Text.Json;

namespace Saga.Dungeon.Rooms.Room_Objects
{
    public static class ContainerDatabase
    {
        private static readonly Dictionary<string, IInteractable> _containers = new(StringComparer.OrdinalIgnoreCase);

        public static void LoadFromFile(string path) {
            var json = HUDTools.ReadAllResourceText(path);
            var containers = JsonSerializer.Deserialize<List<IInteractable>>(json, Program.Options)
                       ?? throw new InvalidOperationException("Failed to deserialize containers.");
            foreach (var container in containers) {
                _containers[container.InteractableId] = container;
            }
        }

        public static IInteractable? GetByInteractableId(string interactableId) =>
            _containers.TryGetValue(interactableId, out var container) ? container.Clone() : null;
    }
}
