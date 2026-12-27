-- Put this Script in ServerScriptService as VehicleSystem.
-- Visual placeholder vehicle; driving physics will be implemented in a later version.
local Workspace = game:GetService("Workspace")
local old = Workspace:FindFirstChild("TestVehicle")
if old then old:Destroy() end
local model = Instance.new("Model")
model.Name = "TestVehicle"
model.Parent = Workspace

local function part(name,size,cf,color,material)
    local p = Instance.new("Part")
    p.Name,p.Size,p.CFrame = name,size,cf
    p.Anchored = true
    p.Color = color
    p.Material = material or Enum.Material.Metal
    p.Parent = model
    return p
end

local chassis = part("Chassis",Vector3.new(8,1,14),CFrame.new(0,3,20),Color3.fromRGB(35,95,160))
model.PrimaryPart = chassis
part("Cabin",Vector3.new(6,2.5,6),CFrame.new(0,4.6,19),Color3.fromRGB(45,55,65),Enum.Material.Glass)
for _, x in ipairs({-3.5,3.5}) do
    for _, z in ipairs({14.5,25.5}) do
        part("Wheel",Vector3.new(1.2,3,3),CFrame.new(x,2.4,z)*CFrame.Angles(0,0,math.rad(90)),Color3.fromRGB(20,20,20),Enum.Material.Rubber)
    end
end
local seat = Instance.new("VehicleSeat")
seat.Name = "DriverSeat"
seat.Size = Vector3.new(2,1,2)
seat.CFrame = CFrame.new(0,4.2,17)
seat.Anchored = true
seat.Parent = model
print("Test vehicle spawned (visual prototype only).")
