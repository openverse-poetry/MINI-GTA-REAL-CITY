-- MINI GTA: REAL CITY — procedural city prototype
-- Put this Script in ServerScriptService as CityGenerator.
local Workspace = game:GetService("Workspace")
local old = Workspace:FindFirstChild("GeneratedCity")
if old then old:Destroy() end
local city = Instance.new("Folder")
city.Name = "GeneratedCity"
city.Parent = Workspace

local BLOCKS = 7
local BLOCK_SIZE = 150
local ROAD_WIDTH = 30
local rng = Random.new(2026)

local function makePart(name, size, cf, color, material)
    local p = Instance.new("Part")
    p.Name, p.Size, p.CFrame = name, size, cf
    p.Anchored = true
    p.Color = color
    p.Material = material or Enum.Material.Concrete
    p.TopSurface = Enum.SurfaceType.Smooth
    p.BottomSurface = Enum.SurfaceType.Smooth
    p.Parent = city
    return p
end

local asphalt = Color3.fromRGB(48, 50, 54)
local sidewalk = Color3.fromRGB(145, 145, 140)
local extent = BLOCKS * BLOCK_SIZE

-- Grid roads and sidewalks.
for i = -BLOCKS, BLOCKS do
    local offset = i * BLOCK_SIZE
    makePart("Road_NS", Vector3.new(ROAD_WIDTH, 1, extent * 2 + BLOCK_SIZE), CFrame.new(offset, 0, 0), asphalt, Enum.Material.Asphalt)
    makePart("Road_EW", Vector3.new(extent * 2 + BLOCK_SIZE, 1, ROAD_WIDTH), CFrame.new(0, 0, offset), asphalt, Enum.Material.Asphalt)
    for _, side in ipairs({-1, 1}) do
        makePart("Sidewalk_NS", Vector3.new(8, 1.2, extent * 2 + BLOCK_SIZE), CFrame.new(offset + side * (ROAD_WIDTH/2 + 4), 0.6, 0), sidewalk)
        makePart("Sidewalk_EW", Vector3.new(extent * 2 + BLOCK_SIZE, 1.2, 8), CFrame.new(0, 0.6, offset + side * (ROAD_WIDTH/2 + 4)), sidewalk)
    end
end

local palette = {
    Color3.fromRGB(180,177,166), Color3.fromRGB(105,117,128),
    Color3.fromRGB(190,185,170), Color3.fromRGB(120,110,102),
    Color3.fromRGB(155,164,168)
}
for x = -BLOCKS, BLOCKS - 1 do
    for z = -BLOCKS, BLOCKS - 1 do
        local cx, cz = (x + 0.5) * BLOCK_SIZE, (z + 0.5) * BLOCK_SIZE
        for n = 1, rng:NextInteger(2, 4) do
            local w, d, h = rng:NextInteger(24,48), rng:NextInteger(24,48), rng:NextInteger(24,130)
            local px, pz = cx + rng:NextNumber(-42,42), cz + rng:NextNumber(-42,42)
            makePart("Building", Vector3.new(w,h,d), CFrame.new(px,h/2+1,pz), palette[rng:NextInteger(1,#palette)])
            for floor = 1, math.floor(h/12) do
                makePart("WindowBand", Vector3.new(math.max(4,w-6),2,0.35), CFrame.new(px,floor*12,pz-d/2-0.2), Color3.fromRGB(45,70,88), Enum.Material.Glass)
            end
        end
    end
end

-- Streetlights.
for i = -BLOCKS, BLOCKS do
    for _, side in ipairs({-1,1}) do
        local x = i * BLOCK_SIZE + side * (ROAD_WIDTH/2 + 7)
        for z = -BLOCKS, BLOCKS do
            local zz = z * BLOCK_SIZE + 22
            makePart("StreetlightPole", Vector3.new(0.7,12,0.7), CFrame.new(x,6,zz), Color3.fromRGB(55,55,58), Enum.Material.Metal)
            makePart("StreetlightLamp", Vector3.new(3,0.5,1.5), CFrame.new(x,12.2,zz), Color3.fromRGB(255,238,180), Enum.Material.Neon)
        end
    end
end
print("MINI GTA city generated:", #city:GetChildren(), "parts")
