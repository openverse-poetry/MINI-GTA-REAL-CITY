-- Put this Script in ServerScriptService as MissionSystem.
local Workspace = game:GetService("Workspace")
local Players = game:GetService("Players")
local old = Workspace:FindFirstChild("MissionPoints")
if old then old:Destroy() end
local folder = Instance.new("Folder")
folder.Name = "MissionPoints"
folder.Parent = Workspace

local marker = Instance.new("Part")
marker.Name = "StarterMission"
marker.Shape = Enum.PartType.Cylinder
marker.Size = Vector3.new(1,12,12)
marker.CFrame = CFrame.new(0,2,-45) * CFrame.Angles(0,0,math.rad(90))
marker.Anchored = true
marker.CanCollide = false
marker.Material = Enum.Material.Neon
marker.Color = Color3.fromRGB(255,190,40)
marker.Parent = folder

local prompt = Instance.new("ProximityPrompt")
prompt.ActionText = "Complete delivery"
prompt.ObjectText = "Starter mission"
prompt.HoldDuration = 1
prompt.MaxActivationDistance = 12
prompt.Parent = marker

local cooldown = {}
prompt.Triggered:Connect(function(player)
    local now = os.clock()
    if cooldown[player] and now - cooldown[player] < 30 then return end
    cooldown[player] = now
    local stats = player:FindFirstChild("leaderstats")
    local cash = stats and stats:FindFirstChild("Cash")
    if cash then cash.Value += 250 end
end)
Players.PlayerRemoving:Connect(function(player) cooldown[player] = nil end)
