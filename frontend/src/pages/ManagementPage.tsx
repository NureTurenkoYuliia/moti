import { useEffect, useState } from "react";
import {
  createAlternative,
  getAllAlternatives,
  updateAlternative,
  deleteAlternative,
  createCriterion,
  getAllCriteria,
  updateCriterion,
  deleteCriterion,
} from "../api/api";
import { Alternative } from "../types/alternative";
import { Criterion } from "../types/criterion";
import "../styles/management.css";

const ManagementPage = () => {
  const [alternatives, setAlternatives] = useState<Alternative[]>([]);
  const [criteria, setCriteria] = useState<Criterion[]>([]);

  const [alternativeName, setAlternativeName] = useState("");
  const [alternativeDescription, setAlternativeDescription] = useState("");

  const [criterionName, setCriterionName] = useState("");
  const [type, setType] = useState(1);
  const [scaleType, setScaleType] = useState(1);
  const [isBenefit, setIsBenefit] = useState(true);
  const [weight, setWeight] = useState(1);

  const [editingAlternativeId, setEditingAlternativeId] = useState<number | null>(null);
  const [editingCriterionId, setEditingCriterionId] = useState<number | null>(null,);

  const loadData = async () => {
    const alternativesResponse = await getAllAlternatives();
    const criteriaResponse = await getAllCriteria();

    setAlternatives(alternativesResponse.data);
    setCriteria(criteriaResponse.data);
  };

  useEffect(() => {
    loadData();
  }, []);

  const handleAddAlternative = async (e: React.FormEvent) => {
    e.preventDefault();

    await createAlternative({
      name: alternativeName,
      description: alternativeDescription,
    });

    setAlternativeName("");
    setAlternativeDescription("");
    loadData();
  };

  const handleDeleteAlternative = async (id: number) => {
    const confirmed = window.confirm(
      "Are you sure you want to delete this alternative?",
    );

    if (!confirmed) return;

    await deleteAlternative(id);
    loadData();
  };

  const handleUpdateAlternative = async (
    id: number,
    name: string,
    description?: string,
  ) => {
    await updateAlternative(id, {
      name,
      description,
    });

    setEditingAlternativeId(null);
    loadData();
  };

  const handleAddCriterion = async (e: React.FormEvent) => {
    e.preventDefault();

    await createCriterion({
      name: criterionName,
      type,
      scaleType,
      isBenefit,
      weight,
    });

    setCriterionName("");
    setWeight(1);
    loadData();
  };

  const handleDeleteCriterion = async (id: number) => {
    const confirmed = window.confirm(
      "Are you sure you want to delete this criterion?",
    );

    if (!confirmed) return;

    await deleteCriterion(id);
    loadData();
  };

  const handleUpdateCriterion = async (
    id: number,
    name: string,
    type: number,
    scaleType: number,
    isBenefit: boolean,
    weight: number,
  ) => {
    await updateCriterion(id, {
      name,
      type,
      scaleType,
      isBenefit,
      weight,
    });

    setEditingCriterionId(null);
    loadData();
  };

  return (
    <div className="management-container">
      <h1>System Management</h1>

      <div className="management-grid">
        <div className="card">
          <h2>Alternatives</h2>

          <form onSubmit={handleAddAlternative}>
            <input
              placeholder="Alternative name"
              value={alternativeName}
              onChange={(e) => setAlternativeName(e.target.value)}
              required
            />

            <input
              placeholder="Description"
              value={alternativeDescription}
              onChange={(e) => setAlternativeDescription(e.target.value)}
            />

            <button type="submit">Add Alternative</button>
          </form>

          {alternatives.map((item) => (
            <div key={item.id} className="item-card">
              {editingAlternativeId === item.id ? (
                <>
                  <input defaultValue={item.name} id={`alt-name-${item.id}`} />

                  <input
                    defaultValue={item.description}
                    id={`alt-desc-${item.id}`}
                  />

                  <button
                    onClick={() =>
                      handleUpdateAlternative(
                        item.id,
                        (
                          document.getElementById(
                            `alt-name-${item.id}`,
                          ) as HTMLInputElement
                        ).value,
                        (
                          document.getElementById(
                            `alt-desc-${item.id}`,
                          ) as HTMLInputElement
                        ).value,
                      )
                    }
                  >
                    Save
                  </button>
                </>
              ) : (
                <>
                  <p>
                    <strong>{item.name}</strong>
                  </p>

                  <p>{item.description}</p>

                  <div className="actions">
                    <button onClick={() => setEditingAlternativeId(item.id)}>
                      Update
                    </button>

                    <button onClick={() => handleDeleteAlternative(item.id)}>
                      Delete
                    </button>
                  </div>
                </>
              )}
            </div>
          ))}
        </div>

        <div className="card">
          <h2>Criteria</h2>

          <form onSubmit={handleAddCriterion}>
            <input
              placeholder="Criterion name"
              value={criterionName}
              onChange={(e) => setCriterionName(e.target.value)}
              required
            />

            <select
              value={type}
              onChange={(e) => setType(Number(e.target.value))}
            >
              <option value={1}>Quantitative</option>
              <option value={2}>Qualitative</option>
            </select>

            <select
              value={scaleType}
              onChange={(e) => setScaleType(Number(e.target.value))}
            >
              <option value={1}>Ordinal</option>
              <option value={2}>Ratio</option>
            </select>

            <select
              value={String(isBenefit)}
              onChange={(e) => setIsBenefit(e.target.value === "true")}
            >
              <option value="true">Benefit</option>
              <option value="false">Cost</option>
            </select>

            <input
              type="number"
              step="0.1"
              placeholder="Weight"
              value={weight}
              onChange={(e) => setWeight(Number(e.target.value))}
              required
            />

            <button type="submit">Add Criterion</button>
          </form>

          {criteria.map((item) => (
            <div key={item.id} className="item-card">
              {editingCriterionId === item.id ? (
                <>
                  <input
                    defaultValue={item.name}
                    id={`criterion-name-${item.id}`}
                  />

                  <select
                    id={`criterion-type-${item.id}`}
                    defaultValue={item.type}
                  >
                    <option value={1}>Quantitative</option>
                    <option value={2}>Qualitative</option>
                  </select>

                  <select
                    id={`criterion-scale-${item.id}`}
                    defaultValue={item.scaleType}
                  >
                    <option value={1}>Ordinal</option>
                    <option value={2}>Ratio</option>
                  </select>

                  <select
                    id={`criterion-benefit-${item.id}`}
                    defaultValue={String(item.isBenefit)}
                  >
                    <option value="true">Benefit</option>
                    <option value="false">Cost</option>
                  </select>

                  <input
                    type="number"
                    step="0.1"
                    defaultValue={item.weight}
                    id={`criterion-weight-${item.id}`}
                  />

                  <button
                    onClick={() =>
                      handleUpdateCriterion(
                        item.id,
                        (
                          document.getElementById(
                            `criterion-name-${item.id}`,
                          ) as HTMLInputElement
                        ).value,
                        Number(
                          (
                            document.getElementById(
                              `criterion-type-${item.id}`,
                            ) as HTMLSelectElement
                          ).value,
                        ),
                        Number(
                          (
                            document.getElementById(
                              `criterion-scale-${item.id}`,
                            ) as HTMLSelectElement
                          ).value,
                        ),
                        (
                          document.getElementById(
                            `criterion-benefit-${item.id}`,
                          ) as HTMLSelectElement
                        ).value === "true",
                        Number(
                          (
                            document.getElementById(
                              `criterion-weight-${item.id}`,
                            ) as HTMLInputElement
                          ).value,
                        ),
                      )
                    }
                  >
                    Save
                  </button>
                </>
              ) : (
                <>
                  <p>
                    <strong>{item.name}</strong>
                  </p>

                  <p>Weight: {item.weight}</p>

                  <div className="actions">
                    <button onClick={() => setEditingCriterionId(item.id)}>
                      Update
                    </button>

                    <button onClick={() => handleDeleteCriterion(item.id)}>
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

export default ManagementPage;
