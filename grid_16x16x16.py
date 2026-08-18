import bpy

# Clear existing mesh objects
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()

# Grid parameters
size = 16
spacing = 1.0

# Generate vertices
vertices = []
for z in range(size):
    for y in range(size):
        for x in range(size):
            vertices.append((x * spacing, y * spacing, z * spacing))

# Generate edges along X-axis
edges = []
for z in range(size):
    for y in range(size):
        for x in range(size - 1):
            idx = z * size * size + y * size + x
            edges.append((idx, idx + 1))

# Generate edges along Y-axis
for z in range(size):
    for y in range(size - 1):
        for x in range(size):
            idx = z * size * size + y * size + x
            edges.append((idx, idx + size))

# Generate edges along Z-axis
for z in range(size - 1):
    for y in range(size):
        for x in range(size):
            idx = z * size * size + y * size + x
            edges.append((idx, idx + size * size))

# Create mesh and object
mesh = bpy.data.meshes.new("Grid_16x16x16")
mesh.from_pydata(vertices, edges, [])
mesh.update()

obj = bpy.data.objects.new("Grid_16x16x16", mesh)
bpy.context.collection.objects.link(obj)
bpy.context.view_layer.objects.active = obj
obj.select_set(True)

print(f"Created grid with {len(vertices)} vertices and {len(edges)} edges")