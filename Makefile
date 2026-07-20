HOME := /home/kana/Kelp
BUILD := ./bin/Release/net10.0

cp:
	dotnet build -c Release
	cp $(BUILD)/Kelp $(HOME)/Kelp
	cp $(BUILD)/Kelp.deps.json $(HOME)/Kelp.deps.json
	cp $(BUILD)/Kelp.dll $(HOME)/Kelp.dll
	cp $(BUILD)/Kelp.pdb $(HOME)/Kelp.pdb
	cp $(BUILD)/Kelp.runtimeconfig.json $(HOME)/Kelp.runtimeconfig.json
	cp $(BUILD)/Newtonsoft.Json.dll $(HOME)/Newtonsoft.Json.dll	
