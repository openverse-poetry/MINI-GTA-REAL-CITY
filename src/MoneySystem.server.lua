-- Put this Script in ServerScriptService as MoneySystem.
local Players = game:GetService("Players")
local ReplicatedStorage = game:GetService("ReplicatedStorage")
local remotes = ReplicatedStorage:FindFirstChild("Remotes") or Instance.new("Folder")
remotes.Name = "Remotes"
remotes.Parent = ReplicatedStorage

local rewardEvent = remotes:FindFirstChild("RequestMissionReward") or Instance.new("RemoteEvent")
rewardEvent.Name = "RequestMissionReward"
rewardEvent.Parent = remotes

Players.PlayerAdded:Connect(function(player)
    local stats = Instance.new("Folder")
    stats.Name = "leaderstats"
    stats.Parent = player
    local cash = Instance.new("IntValue")
    cash.Name = "Cash"
    cash.Value = 500
    cash.Parent = stats
end)

-- Rewards are determined on the server, never by a client-supplied amount.
local lastReward = {}
rewardEvent.OnServerEvent:Connect(function(player)
    local now = os.clock()
    if lastReward[player] and now - lastReward[player] < 5 then return end
    lastReward[player] = now
    local stats = player:FindFirstChild("leaderstats")
    local cash = stats and stats:FindFirstChild("Cash")
    if cash then cash.Value += 100 end
end)
Players.PlayerRemoving:Connect(function(player) lastReward[player] = nil end)
