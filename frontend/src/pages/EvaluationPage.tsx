import { useEffect, useState } from "react";
import {
  getAllLprs,
  getAllAlternatives,
  getAllCriteria,
  getAllVectors,
  evaluateAlternative,
  getAlternativeById,
  getCriterionById,
  updateVector,
  deleteVector,
} from "../api/api";
import "../styles/evaluation.css";

const EvaluationPage = () => {
  const [alternatives, setAlternatives] = useState<any[]>([]);
  const [criteria, setCriteria] = useState<any[]>([]);
  const [vectors, setVectors] = useState<any[]>([]);
  const [sortBy, setSortBy] = useState("alternative");
  const [alternativeNames, setAlternativeNames] = useState<Record<number, string>>({});
  const [criterionNames, setCriterionNames] = useState<Record<number, string>>({});
  const [lprs, setLprs] = useState<any[]>([]);
  
  const [lprId, setLprId] = useState(0);
  const [alternativeId, setAlternativeId] = useState(0);
  const [criterionId, setCriterionId] = useState(0);
  const [value, setValue] = useState(0); 
  
  const [editingVectorId, setEditingVectorId] = useState<number | null>(null);
  const [editValue, setEditValue] = useState<string>(""); 

  useEffect(() => {
    loadData();
  }, []);

  const loadNames = async (vectorsData: any[]) => {
    const uniqueAlternativeIds = [...new Set(vectorsData.map((x) => x.alternativeId))];
    const uniqueCriterionIds = [...new Set(vectorsData.map((x) => x.criterionId))];

    const alternativeMap: Record<number, string> = {};
    const criterionMap: Record<number, string> = {};

    for (const id of uniqueAlternativeIds) {
      const response = await getAlternativeById(id);
      alternativeMap[id] = response.data.name;
    }

    for (const id of uniqueCriterionIds) {
      const response = await getCriterionById(id);
      criterionMap[id] = response.data.name;
    }

    setAlternativeNames(alternativeMap);
    setCriterionNames(criterionMap);
  };

  const loadData = async () => {
    const lprsResponse = await getAllLprs();
    const alternativesResponse = await getAllAlternatives();
    const criteriaResponse = await getAllCriteria();
    const vectorsResponse = await getAllVectors();

    const vectorsData = vectorsResponse.data;

    setLprs(lprsResponse.data);
    setAlternatives(alternativesResponse.data);
    setCriteria(criteriaResponse.data);
    setVectors(vectorsData);

    await loadNames(vectorsData);
  };

  const sortedVectors = [...vectors].sort((a, b) => {
    if (sortBy === "alternative") {
      const nameA = alternativeNames[a.alternativeId] || "";
      const nameB = alternativeNames[b.alternativeId] || "";
      return nameA.localeCompare(nameB);
    }

    if (sortBy === "criterion") {
      const nameA = criterionNames[a.criterionId] || "";
      const nameB = criterionNames[b.criterionId] || "";
      return nameA.localeCompare(nameB);
    }

    return 0;
  });

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    await evaluateAlternative({
      lprId,
      alternativeId,
      criterionId,
      value,
    });

    setValue(0);
    loadData();
  };

  const startEditing = (item: any) => {
    setEditingVectorId(item.id);
    setEditValue(String(item.value)); 
  };

  const handleUpdateVector = async (id: number) => {
    const numericValue = Number(editValue);
    if (isNaN(numericValue)) return;

    await updateVector(id, numericValue);

    setEditingVectorId(null);
    setEditValue("");
    await loadData(); 
  };

  const handleDeleteVector = async (id: number) => {
    const confirmed = window.confirm("Are you sure you want to delete this vector?");
    if (!confirmed) return;

    await deleteVector(id);
    loadData();
  };

  return (
    <div className="evaluation-container">
      <div className="evaluation-card">
        <h2>Evaluate Alternative</h2>

        <form onSubmit={handleSubmit}>
          <select value={lprId} onChange={(e) => setLprId(Number(e.target.value))}>
            <option value={0}>Select LPR</option>
            {lprs.map((item) => (
              <option key={item.id} value={item.id}>
                {item.name}
              </option>
            ))}
          </select>
          
          <label>Alternative</label>
          <select
            value={alternativeId}
            onChange={(e) => setAlternativeId(Number(e.target.value))}
            required
          >
            <option value={0}>Select alternative</option>
            {alternatives.map((item) => (
              <option key={item.id} value={item.id}>
                {item.name}
              </option>
            ))}
          </select>

          <label>Criterion</label>
          <select
            value={criterionId}
            onChange={(e) => setCriterionId(Number(e.target.value))}
            required
          >
            <option value={0}>Select criterion</option>
            {criteria.map((item) => (
              <option key={item.id} value={item.id}>
                {item.name}
              </option>
            ))}
          </select>

          <label>Value</label>
          <input
            type="number"
            step="0.1"
            value={value}
            onChange={(e) => setValue(Number(e.target.value))}
            required
          />

          <button type="submit">Save Evaluation</button>
        </form>

        <div className="vectors-section">
          <h3>All Evaluations</h3>

          <div className="sort-block">
            <label>Sort by:</label>
            <select value={sortBy} onChange={(e) => setSortBy(e.target.value)}>
              <option value="alternative">Alternative</option>
              <option value="criterion">Criterion</option>
            </select>
          </div>

          {sortedVectors.map((item) => (
            <div key={item.id} className="item-card">
              {editingVectorId === item.id ? (
                <>
                  <span>{alternativeNames[item.alternativeId] || "Alternative"}</span>
                  <span>{" → "}</span>
                  <span>{criterionNames[item.criterionId] || "Criterion"}</span>
                  
                  <input
                    type="number"
                    step="0.1"
                    value={editValue}
                    onChange={(e) => setEditValue(e.target.value)}
                    autoFocus
                  />

                  <button onClick={() => handleUpdateVector(item.id)}>
                    Save
                  </button>
                  <button
                    className="cancel-btn"
                    onClick={() => {
                      setEditingVectorId(null);
                      setEditValue("");
                    }}
                  >
                    Cancel
                  </button>
                </>
              ) : (
                <>
                  <p>
                    <strong>
                      {alternativeNames[item.alternativeId]} → {criterionNames[item.criterionId]}
                    </strong>
                  </p>

                  <p>Value: {item.value}</p>

                  <div className="actions">
                    <button onClick={() => startEditing(item)}>
                      Update
                    </button>
                    <button onClick={() => handleDeleteVector(item.id)}>
                      Delete
                    </button>
                  </div>
                </>
              )}
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};

export default EvaluationPage;
