#pragma once

// 현재 사용 하지 않음.;
class CGlobalData
{
private:
	static CGlobalData *pInstance;
	~CGlobalData(){} ;
public:
	static CGlobalData& getInstance()
	{
		if(pInstance == NULL) pInstance = new CGlobalData;
		return *pInstance;
	}

	static CGlobalData* getInstancePtr()
	{
		if(pInstance == NULL) pInstance = new CGlobalData;
		return pInstance;
	}

	static void releaseInstance()
	{
		if(pInstance != NULL) delete pInstance;
	}
	
	

};

